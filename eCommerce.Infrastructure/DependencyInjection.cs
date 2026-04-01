using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using eCommerce.Infrastructure.DBContext;
using eCommerce.Infrastructure.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;
public static class DependencyInjection
{
    // Extension Method
    public static IServiceCollection AddInfraStructure(this IServiceCollection serviceCollection)
    {
        // TO DO add infrastructure services related stuff to this method
        serviceCollection.AddTransient<IUsersRepository, UsersRepository>();
        serviceCollection.AddTransient<DapperDBContext>();
        return serviceCollection;

    }
}

