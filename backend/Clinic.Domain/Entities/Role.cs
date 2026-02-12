namespace Clinic.Domain.Entities;

/// <summary>
/// System roles for authorization.
/// </summary>
public enum RoleType
{
    Admin = 1,
    User = 2,
    Viewer = 3
}

/// <summary>
/// Represents a role in the system.
/// </summary>
public class Role
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public RoleType Type { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
