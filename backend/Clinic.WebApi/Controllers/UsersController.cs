using Microsoft.AspNetCore.Mvc;
using Clinic.Application.Auth;
using Clinic.Application.Auth.DTOs;
using Clinic.WebApi.Filters;

namespace Clinic.WebApi.Controllers;

/// <summary>
/// User management endpoints.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[RequireAuthentication]
public class UsersController : BaseApiController
{
    private readonly IUserService _userService;
    private readonly ICurrentUser _currentUser;

    public UsersController(IUserService userService, ICurrentUser currentUser)
    {
        _userService = userService;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Get all users in the current tenant.
    /// </summary>
    [HttpGet]
    [RequirePermission(Permissions.UsersView)]
    [ProducesResponseType(typeof(IReadOnlyList<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _userService.GetAllUsersAsync(_currentUser.TenantId, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Get a user by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [RequirePermission(Permissions.UsersView)]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _userService.GetUserByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Create a new user.
    /// </summary>
    [HttpPost]
    [RequirePermission(Permissions.UsersCreate)]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _userService.CreateUserAsync(_currentUser.TenantId, request, cancellationToken);
        return HandleCreatedResult(result, nameof(GetById), new { id = result.Value?.Id });
    }

    /// <summary>
    /// Assign a role to a user.
    /// </summary>
    [HttpPut("{id:guid}/role")]
    [RequirePermission(Permissions.UsersEdit)]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignRole(Guid id, [FromBody] AssignRoleRequest request, CancellationToken cancellationToken)
    {
        var result = await _userService.AssignRoleAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Assign branches to a user.
    /// </summary>
    [HttpPut("{id:guid}/branches")]
    [RequirePermission(Permissions.UsersEdit)]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignBranches(Guid id, [FromBody] AssignBranchesRequest request, CancellationToken cancellationToken)
    {
        var result = await _userService.AssignBranchesAsync(id, request, cancellationToken);
        return HandleResult(result);
    }
}
