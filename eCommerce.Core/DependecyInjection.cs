using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using eCommerce.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Core;

public static class DependencyInjection
{
    // Extension Method
    public static IServiceCollection AddCore(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddTransient<IUsersService, UsersService>();
        // Add  model validation classes to the service collection
        serviceCollection.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        serviceCollection.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

        // TO DO add Core services related stuff to this method
        return serviceCollection;

    }
}

