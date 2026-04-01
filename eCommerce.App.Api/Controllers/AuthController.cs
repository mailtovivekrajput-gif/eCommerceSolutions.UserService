using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace eCommerce.App.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IUsersService usersService, ILogger<AuthController> logger) : ControllerBase
{
    private readonly ILogger<AuthController> _logger = logger;
    private readonly IUsersService _usersService = usersService;

    [HttpGet]
    [Route("Login")]
    public async Task<ActionResult<AuthenticationResponse>> Login(string userName, string password)
    {
        try
        {
            var loginRequest = new LoginRequest(userName, password);
            var response = await _usersService.Login(loginRequest);
            if (response == null)
            {
                return BadRequest();
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the login request.");
            throw;
        }
    }

    [HttpPost]
    [Route("Register")]
    public async Task<ActionResult<AuthenticationResponse>> Register(RegisterRequest registerRequest)
    {
        try
        {
            var response = await _usersService.Register(registerRequest);
            if (response == null)
            {
                return BadRequest();
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the registration request.");
            throw;
        }
    }
}