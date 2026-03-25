using FluentValidation;
using Forum.Application.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;


namespace Forum.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Adds MediatR, FluentValidation, and the validation pipeline behavior to the service collection
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });
        
        services.AddValidatorsFromAssembly(assembly);
        return services;
    }
}