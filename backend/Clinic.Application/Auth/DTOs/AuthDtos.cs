namespace Clinic.Application.Auth.DTOs;

public record LoginRequest(string Username, string Password);

public record LoginResponse(
    string Token,
    DateTime ExpiresAt,
    UserDto User
);

public record UserDto(
    Guid Id,
    Guid TenantId,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    string RoleName,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<BranchDto> Branches
);

public record BranchDto(
    Guid Id,
    string Name,
    bool IsPrimary
);

public record CreateUserRequest(
    string Username,
    string Email,
    string Password,
    string? FirstName,
    string? LastName,
    Guid RoleId,
    List<Guid> BranchIds
);

public record AssignRoleRequest(Guid RoleId);

public record AssignBranchesRequest(List<Guid> BranchIds, Guid? PrimaryBranchId);
