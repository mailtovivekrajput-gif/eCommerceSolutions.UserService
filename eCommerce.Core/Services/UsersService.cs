using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.ServiceContracts;
using Microsoft.Extensions.Logging;
namespace eCommerce.Core.Services;
public class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepository;
    private readonly ILogger<UsersService> _logger;
    private readonly IMapper _mapper;
    public UsersService(IUsersRepository usersRepository, ILogger<UsersService> logger, IMapper mapper)
    {
        _usersRepository = usersRepository;
        _logger = logger;
        _mapper = mapper;
    }
    public async Task<AuthenticationResponse> Login(LoginRequest loginRequest)
    {
        try { 
            var user = await _usersRepository.GetUserByUserName(loginRequest.userName, loginRequest.password);
            if (user == null)
            {
                _logger.LogWarning("Login failed for user with username: {UserName}", loginRequest.userName);
                return new AuthenticationResponse { isSuccess = false, token = null };
            }
            return _mapper.Map<AuthenticationResponse>(user);

        }
        catch { 
        _logger.LogError("An error occurred while logging in the user with username: {UserName}", loginRequest.userName);
         throw;  
        }
    }

    public async Task<AuthenticationResponse> Register(RegisterRequest registerRequest)
    {
        try
        {
            ApplicationUser appUser = new ApplicationUser() { UserID = Guid.NewGuid(), 
                UserName = registerRequest.userName, Email = registerRequest.email, FirstName = registerRequest.firstName,
                LastName = registerRequest.lastName, Gender = registerRequest.gender , Password = registerRequest.password
            };
            var user = _mapper.Map<ApplicationUser>(appUser);
            var createdUser = await _usersRepository.AddUser(user);
            if(createdUser == null) {
                _logger.LogWarning("Registration failed for user with username: {UserName}", registerRequest.userName);
                return new AuthenticationResponse { isSuccess = false, token = null };
            }
            return _mapper.Map<AuthenticationResponse>(createdUser);

        }
        catch
        {
            _logger.LogError("An error occurred while registering the user with username: {UserName}", registerRequest?.userName);
            throw;
        }
    }   
}
