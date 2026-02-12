namespace Clinic.Domain.Entities;

/// <summary>
/// System permissions for fine-grained access control.
/// </summary>
public enum PermissionType
{
    // Patient permissions
    PatientsView = 100,
    PatientsCreate = 101,
    PatientsEdit = 102,
    PatientsDelete = 103,

    // Appointment permissions
    AppointmentsView = 200,
    AppointmentsCreate = 201,
    AppointmentsEdit = 202,
    AppointmentsDelete = 203,

    // User management permissions
    UsersView = 300,
    UsersCreate = 301,
    UsersEdit = 302,
    UsersDelete = 303,

    // Branch management permissions
    BranchesView = 400,
    BranchesCreate = 401,
    BranchesEdit = 402,
    BranchesDelete = 403
}

/// <summary>
/// Represents a permission in the system.
/// </summary>
public class Permission
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public PermissionType Type { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

/// <summary>
/// Many-to-many relationship between Role and Permission.
/// </summary>
public class RolePermission
{
    public Guid RoleId { get; set; }
    public Role? Role { get; set; }

    public Guid PermissionId { get; set; }
    public Permission? Permission { get; set; }
}
