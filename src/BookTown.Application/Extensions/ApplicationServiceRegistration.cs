using BookTown.Application.Mappings;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BookTown.Application.Extensions;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Application mapping profiles + Infrastructure mapping profiles
        // both discovered via assembly scanning in InfrastructureServiceRegistration
        services.AddAutoMapper(typeof(MappingProfile));
        services.AddValidatorsFromAssembly(typeof(ApplicationServiceRegistration).Assembly);
        return services;
    }
}
