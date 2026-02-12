namespace Clinic.Application.Patients.DTOs;

public record PatientDto(
    Guid Id,
    Guid TenantId,
    string FirstName,
    string LastName,
    string FullName,
    string PhoneNumber,
    string? Email,
    DateTime? DateOfBirth,
    string? Address,
    Guid? PrimaryBranchId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CreatePatientRequest(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    DateTime? DateOfBirth,
    string? Address,
    Guid? PrimaryBranchId);

public record UpdatePatientRequest(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    DateTime? DateOfBirth,
    string? Address,
    Guid? PrimaryBranchId);
