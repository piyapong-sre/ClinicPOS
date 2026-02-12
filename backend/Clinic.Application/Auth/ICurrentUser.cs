namespace Clinic.Application.Auth;

/// <summary>
/// Represents the current authenticated user context.
/// </summary>
public interface ICurrentUser
{
    Guid UserId { get; }
    Guid TenantId { get; }
    string Username { get; }
    string RoleName { get; }
    IReadOnlyList<string> Permissions { get; }
    IReadOnlyList<Guid> BranchIds { get; }

    bool IsAuthenticated { get; }
    bool HasPermission(string permission);
}

public class CurrentUser : ICurrentUser
{
    public Guid UserId { get; private set; }
    public Guid TenantId { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string RoleName { get; private set; } = string.Empty;
    public IReadOnlyList<string> Permissions { get; private set; } = Array.Empty<string>();
    public IReadOnlyList<Guid> BranchIds { get; private set; } = Array.Empty<Guid>();

    public bool IsAuthenticated => UserId != Guid.Empty;

    public bool HasPermission(string permission)
    {
        return Permissions.Contains(permission);
    }

    public void SetUser(Guid userId, Guid tenantId, string username, string roleName,
        IEnumerable<string> permissions, IEnumerable<Guid> branchIds)
    {
        UserId = userId;
        TenantId = tenantId;
        Username = username;
        RoleName = roleName;
        Permissions = permissions.ToList().AsReadOnly();
        BranchIds = branchIds.ToList().AsReadOnly();
    }
}
