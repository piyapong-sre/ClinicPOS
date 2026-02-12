using System.Security.Claims;
using Clinic.Application.Auth;
using Clinic.Application.Tenants;
using Clinic.WebApi.Filters;

namespace Clinic.WebApi.Middleware;

/// <summary>
/// Middleware that extracts JWT token and populates the current user context.
/// </summary>
public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;

    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IJwtTokenService jwtTokenService,
        CurrentUser currentUser, ITenantContext tenantContext)
    {
        var endpoint = context.GetEndpoint();

        // Check if endpoint allows anonymous access
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymousFilter>() != null)
        {
            await _next(context);
            return;
        }

        // Skip authentication for health checks and OpenAPI endpoints
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.StartsWith("/health") || path.StartsWith("/openapi") || path.StartsWith("/swagger") || path.StartsWith("/api/auth/login"))
        {
            await _next(context);
            return;
        }

        // Extract Bearer token from Authorization header
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogDebug("No Bearer token found in request");
            await _next(context);
            return;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        var principal = jwtTokenService.ValidateToken(token);

        if (principal == null)
        {
            _logger.LogWarning("Invalid JWT token");
            await _next(context);
            return;
        }

        // Extract claims
        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? principal.FindFirst("sub")?.Value;
        var tenantIdClaim = principal.FindFirst("tenantId")?.Value;
        var usernameClaim = principal.FindFirst("username")?.Value ?? "";
        var roleClaim = principal.FindFirst("role")?.Value ?? "";
        var permissionClaims = principal.FindAll("permission").Select(c => c.Value).ToList();
        var branchIdClaims = principal.FindAll("branchId")
            .Select(c => Guid.TryParse(c.Value, out var id) ? id : Guid.Empty)
            .Where(id => id != Guid.Empty)
            .ToList();

        if (Guid.TryParse(userIdClaim, out var userId) && Guid.TryParse(tenantIdClaim, out var tenantId))
        {
            currentUser.SetUser(userId, tenantId, usernameClaim, roleClaim, permissionClaims, branchIdClaims);
            tenantContext.SetTenant(tenantId);

            _logger.LogDebug("Authenticated user: {Username}, Role: {Role}, TenantId: {TenantId}",
                usernameClaim, roleClaim, tenantId);
        }

        await _next(context);
    }
}

public static class AuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseJwtAuthentication(this IApplicationBuilder app)
    {
        return app.UseMiddleware<AuthenticationMiddleware>();
    }
}
