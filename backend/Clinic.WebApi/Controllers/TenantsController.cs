using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Clinic.Infrastructure.Persistence;
using Clinic.Domain.Entities;

namespace Clinic.WebApi.Controllers;

/// <summary>
/// API endpoints for tenant management (for demo/testing purposes).
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class TenantsController : ControllerBase
{
    private readonly ClinicDbContext _context;

    public TenantsController(ClinicDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all tenants.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var tenants = await _context.Tenants
            .IgnoreQueryFilters()
            .Where(t => t.IsActive)
            .ToListAsync(cancellationToken);

        return Ok(tenants);
    }

    /// <summary>
    /// Create a new tenant.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTenantRequest request, CancellationToken cancellationToken)
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Subdomain = request.Subdomain,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetAll), new { id = tenant.Id }, tenant);
    }
}

public record CreateTenantRequest(string Name, string Subdomain);
