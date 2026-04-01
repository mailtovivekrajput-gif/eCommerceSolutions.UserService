using eCommerce.Core.Common;
namespace eCommerce.Core.DTO;

public record RegisterRequest(string userName, string firstName, string lastName, string email, string password,  string gender);
