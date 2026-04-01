using Dapper;
using eCommerce.Core.Entities;
using eCommerce.Core.ServiceContracts;
using eCommerce.Infrastructure.DBContext;

namespace eCommerce.Infrastructure.Repository;

public class UsersRepository : IUsersRepository
{
    private readonly DapperDBContext _dbContext;
    
    public UsersRepository(DapperDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ApplicationUser> AddUser(ApplicationUser? user)
    {
        var query = "INSERT INTO public.\"tblUsers\" (\"UserID\", \"UserName\", \"Password\", \"FirstName\", \"LastName\", \"Email\", \"Gender\") VALUES (@UserID,@UserName,@Password, @FirstName, @lastName, @Email, @Gender);";
        int result = await _dbContext.DbConnection.ExecuteAsync(query, user);
        if(result > 0)
        {
            return user!;
        }
        else
        {
            return null!;
        }
    }

   public async Task<ApplicationUser> GetUserByUserName(string? userName, string? password)
    {
        var parameters = new { UserName = userName, Password = password };
        var query = "SELECT \"UserID\", \"UserName\", \"Password\", \"FirstName\", \"LastName\", \"Email\", \"Gender\" FROM public.\"tblUsers\" WHERE \"UserName\" = @UserName AND \"Password\" = @Password;";
        var user = await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, parameters);
        if (user != null)
        {
            return user;
        }
        return null!;


    }

    
}
