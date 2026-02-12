namespace Clinic.Domain.Entities;

/// <summary>
/// Represents a user in the system.
/// </summary>
public class User
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid RoleId { get; set; }

    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public Tenant? Tenant { get; set; }
    public Role? Role { get; set; }
    public ICollection<UserBranch> UserBranches { get; set; } = new List<UserBranch>();
}

/// <summary>
/// Many-to-many relationship between User and Branch.
/// </summary>
public class UserBranch
{
    public Guid UserId { get; set; }
    public User? User { get; set; }

    public Guid BranchId { get; set; }
    public Branch? Branch { get; set; }

    public bool IsPrimary { get; set; } = false;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
}
