using Microsoft.EntityFrameworkCore;
using Clinic.Application.Auth.DTOs;
using Clinic.Application.Common;
using Clinic.Domain.Entities;

namespace Clinic.Application.Auth;

public interface IUserService
{
    Task<Result<UserDto>> CreateUserAsync(Guid tenantId, CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserDto>> AssignRoleAsync(Guid userId, AssignRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserDto>> AssignBranchesAsync(Guid userId, AssignBranchesRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<UserDto>>> GetAllUsersAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result<UserDto>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
}

public class UserService : IUserService
{
    private readonly DbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(DbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<UserDto>> CreateUserAsync(Guid tenantId, CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        // Check if username already exists
        var existingUser = await _dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Username == request.Username, cancellationToken);

        if (existingUser != null)
        {
            return Result<UserDto>.Failure(Error.Conflict("Username already exists."));
        }

        // Verify role exists
        var role = await _dbContext.Set<Role>()
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role == null)
        {
            return Result<UserDto>.Failure(Error.NotFound("Role", request.RoleId));
        }

        // Verify branches exist and belong to tenant
        var branches = await _dbContext.Set<Branch>()
            .Where(b => request.BranchIds.Contains(b.Id) && b.TenantId == tenantId)
            .ToListAsync(cancellationToken);

        if (branches.Count != request.BranchIds.Count)
        {
            return Result<UserDto>.Failure("InvalidBranches", "One or more branches are invalid or do not belong to this tenant.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            RoleId = request.RoleId,
            Username = request.Username,
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Assign branches
        foreach (var branchId in request.BranchIds)
        {
            user.UserBranches.Add(new UserBranch
            {
                UserId = user.Id,
                BranchId = branchId,
                IsPrimary = branchId == request.BranchIds.First(),
                AssignedAt = DateTime.UtcNow
            });
        }

        _dbContext.Set<User>().Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<UserDto>.Success(MapToDto(user, role, branches));
    }

    public async Task<Result<UserDto>> AssignRoleAsync(Guid userId, AssignRoleRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Set<User>()
            .Include(u => u.UserBranches)
                .ThenInclude(ub => ub.Branch)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            return Result<UserDto>.Failure(Error.NotFound("User", userId));
        }

        var role = await _dbContext.Set<Role>()
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role == null)
        {
            return Result<UserDto>.Failure(Error.NotFound("Role", request.RoleId));
        }

        user.RoleId = request.RoleId;
        user.Role = role;
        user.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var branches = user.UserBranches.Select(ub => ub.Branch!).ToList();
        return Result<UserDto>.Success(MapToDto(user, role, branches));
    }

    public async Task<Result<UserDto>> AssignBranchesAsync(Guid userId, AssignBranchesRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Set<User>()
            .Include(u => u.Role)
                .ThenInclude(r => r!.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .Include(u => u.UserBranches)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            return Result<UserDto>.Failure(Error.NotFound("User", userId));
        }

        // Verify branches exist and belong to tenant
        var branches = await _dbContext.Set<Branch>()
            .Where(b => request.BranchIds.Contains(b.Id) && b.TenantId == user.TenantId)
            .ToListAsync(cancellationToken);

        if (branches.Count != request.BranchIds.Count)
        {
            return Result<UserDto>.Failure("InvalidBranches", "One or more branches are invalid or do not belong to this tenant.");
        }

        // Remove existing branch associations
        _dbContext.Set<UserBranch>().RemoveRange(user.UserBranches);

        // Add new branch associations
        user.UserBranches.Clear();
        foreach (var branchId in request.BranchIds)
        {
            user.UserBranches.Add(new UserBranch
            {
                UserId = user.Id,
                BranchId = branchId,
                IsPrimary = branchId == (request.PrimaryBranchId ?? request.BranchIds.First()),
                AssignedAt = DateTime.UtcNow
            });
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<UserDto>.Success(MapToDto(user, user.Role!, branches));
    }

    public async Task<Result<IReadOnlyList<UserDto>>> GetAllUsersAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var users = await _dbContext.Set<User>()
            .Include(u => u.Role)
                .ThenInclude(r => r!.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .Include(u => u.UserBranches)
                .ThenInclude(ub => ub.Branch)
            .Where(u => u.TenantId == tenantId && u.IsActive)
            .ToListAsync(cancellationToken);

        var userDtos = users.Select(u => MapToDto(u, u.Role!, u.UserBranches.Select(ub => ub.Branch!).ToList())).ToList();
        return Result<IReadOnlyList<UserDto>>.Success(userDtos.AsReadOnly());
    }

    public async Task<Result<UserDto>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Set<User>()
            .Include(u => u.Role)
                .ThenInclude(r => r!.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .Include(u => u.UserBranches)
                .ThenInclude(ub => ub.Branch)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            return Result<UserDto>.Failure(Error.NotFound("User", userId));
        }

        return Result<UserDto>.Success(MapToDto(user, user.Role!, user.UserBranches.Select(ub => ub.Branch!).ToList()));
    }

    private static UserDto MapToDto(User user, Role role, List<Branch> branches)
    {
        var permissions = role.RolePermissions
            .Select(rp => rp.Permission?.Type.ToString() ?? "")
            .Where(p => !string.IsNullOrEmpty(p))
            .ToList();

        var branchDtos = user.UserBranches.Select(ub => new BranchDto(
            ub.BranchId,
            branches.FirstOrDefault(b => b.Id == ub.BranchId)?.Name ?? "",
            ub.IsPrimary
        )).ToList();

        return new UserDto(
            user.Id,
            user.TenantId,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            role.Name,
            permissions.AsReadOnly(),
            branchDtos.AsReadOnly()
        );
    }
}
