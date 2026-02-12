using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Clinic.Application.Auth;
using Clinic.Application.Patients;
using Clinic.Application.Tenants;

namespace Clinic.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register FluentValidation validators
        services.AddValidatorsFromAssemblyContaining<IApplicationMarker>();

        // Register tenant context
        services.AddScoped<ITenantContext, TenantContext>();

        // Register current user context
        services.AddScoped<CurrentUser>();
        services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<CurrentUser>());

        // Register auth services
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();

        // Register services
        services.AddScoped<IPatientService, PatientService>();

        return services;
    }
}

/// <summary>
/// Marker interface for assembly scanning.
/// </summary>
public interface IApplicationMarker { }
