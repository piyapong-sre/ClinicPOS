using Clinic.Domain.Common;

namespace Clinic.Domain.Entities;

/// <summary>
/// Represents a patient in the clinic system.
/// </summary>
public class Patient : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }

    /// <summary>
    /// Optional primary branch for this patient.
    /// </summary>
    public Guid? PrimaryBranchId { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
