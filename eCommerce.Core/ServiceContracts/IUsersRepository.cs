using eCommerce.Core.Entities;

namespace eCommerce.Core.ServiceContracts;
public interface IUsersRepository
{
    Task<ApplicationUser> GetUserByUserName(string userName, string password);
    Task<ApplicationUser> AddUser(ApplicationUser user);
}
