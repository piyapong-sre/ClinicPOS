using Clinic.Application.Tenants;

namespace Clinic.WebApi.Middleware;

/// <summary>
/// Middleware to extract and set tenant context from request headers.
/// </summary>
public class TenantMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantMiddleware> _logger;

    public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        // Skip tenant resolution for health checks, OpenAPI endpoints, and auth endpoints
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.StartsWith("/health") ||
            path.StartsWith("/openapi") ||
            path.StartsWith("/swagger") ||
            path.StartsWith("/api/auth"))
        {
            await _next(context);
            return;
        }

        // Try to get tenant ID from header
        const string TenantHeaderName = "X-Tenant-Id";

        if (context.Request.Headers.TryGetValue(TenantHeaderName, out var tenantIdHeader))
        {
            if (Guid.TryParse(tenantIdHeader.FirstOrDefault(), out var tenantId))
            {
                tenantContext.SetTenant(tenantId);
                _logger.LogDebug("Tenant context set to {TenantId}", tenantId);
            }
            else
            {
                _logger.LogWarning("Invalid tenant ID format in header: {TenantId}", tenantIdHeader.ToString());
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new { error = "Invalid tenant ID format." });
                return;
            }
        }
        else
        {
            _logger.LogWarning("Missing tenant ID header");
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = "Tenant ID header is required." });
            return;
        }

        await _next(context);
    }
}

public static class TenantMiddlewareExtensions
{
    public static IApplicationBuilder UseTenantMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<TenantMiddleware>();
    }
}
