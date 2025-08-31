using Abstractions.Interfaces;
using Application.AutoMapper;
using Application.Services;
using Application.Uteis;
using FluentValidation;
using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<SignalRHubService>();
        services.AddSignalR();
        
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        AutoMapperConfig.RegisterMappings();

        services.AddScoped<IBusinessValidation, BusinessValidation>();
        services.AddScoped(typeof(IResultOutput<>), typeof(ResultOutput<>));
        return services;
    }
}
