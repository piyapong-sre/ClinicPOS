using Microsoft.EntityFrameworkCore;
using Clinic.Application.Auth.DTOs;
using Clinic.Application.Common;
using Clinic.Domain.Entities;

namespace Clinic.Application.Auth;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}

public class AuthService : IAuthService
{
    private readonly DbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(DbContext dbContext, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Set<User>()
            .Include(u => u.Role)
                .ThenInclude(r => r!.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .Include(u => u.UserBranches)
                .ThenInclude(ub => ub.Branch)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive, cancellationToken);

        if (user == null)
        {
            return Result<LoginResponse>.Failure(Error.Unauthorized("Invalid username or password."));
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result<LoginResponse>.Failure(Error.Unauthorized("Invalid username or password."));
        }

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var permissions = user.Role?.RolePermissions
            .Select(rp => rp.Permission?.Type.ToString() ?? "")
            .Where(p => !string.IsNullOrEmpty(p))
            .ToList() ?? new List<string>();

        var branchIds = user.UserBranches.Select(ub => ub.BranchId).ToList();

        var token = _jwtTokenService.GenerateToken(user, permissions, branchIds);

        var branches = user.UserBranches.Select(ub => new BranchDto(
            ub.BranchId,
            ub.Branch?.Name ?? "",
            ub.IsPrimary
        )).ToList();

        var userDto = new UserDto(
            user.Id,
            user.TenantId,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Role?.Name ?? "Unknown",
            permissions.AsReadOnly(),
            branches.AsReadOnly()
        );

        var response = new LoginResponse(
            token,
            DateTime.UtcNow.AddMinutes(480),
            userDto
        );

        return Result<LoginResponse>.Success(response);
    }
}
