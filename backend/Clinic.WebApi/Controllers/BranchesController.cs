using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Clinic.Application.Auth;
using Clinic.Infrastructure.Persistence;
using Clinic.WebApi.Filters;

namespace Clinic.WebApi.Controllers;

/// <summary>
/// Branch management endpoints.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[RequireAuthentication]
public class BranchesController : ControllerBase
{
    private readonly ClinicDbContext _context;
    private readonly ICurrentUser _currentUser;

    public BranchesController(ClinicDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Get all branches in the current tenant.
    /// </summary>
    [HttpGet]
    [RequirePermission(Permissions.BranchesView)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var branches = await _context.Branches
            .Where(b => b.TenantId == _currentUser.TenantId && b.IsActive)
            .Select(b => new BranchResponse(b.Id, b.Name, b.Address, b.Phone))
            .ToListAsync(cancellationToken);

        return Ok(branches);
    }

    /// <summary>
    /// Get all roles available in the system.
    /// </summary>
    [HttpGet("/api/roles")]
    [RequirePermission(Permissions.UsersView)]
    public async Task<IActionResult> GetRoles(CancellationToken cancellationToken)
    {
        var roles = await _context.Roles
            .Select(r => new RoleResponse(r.Id, r.Name, r.Description))
            .ToListAsync(cancellationToken);

        return Ok(roles);
    }
}

public record BranchResponse(Guid Id, string Name, string? Address, string? Phone);
public record RoleResponse(Guid Id, string Name, string? Description);
