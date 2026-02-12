using Clinic.Application.Common;
using Clinic.Application.Patients.DTOs;
using Clinic.Application.Tenants;
using Clinic.Domain.Entities;
using Clinic.Domain.Repositories;

namespace Clinic.Application.Patients;

public class PatientService : IPatientService
{
    private readonly IRepository<Patient> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public PatientService(
        IRepository<Patient> repository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<Result<PatientDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var patient = await _repository.GetByIdAsync(id, cancellationToken);

        if (patient == null)
        {
            return Result<PatientDto>.Failure(Error.NotFound("Patient", id));
        }

        return Result<PatientDto>.Success(MapToDto(patient));
    }

    public async Task<Result<PagedResult<PatientDto>>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var patients = await _repository.GetAllAsync(cancellationToken);
        var totalCount = await _repository.CountAsync(cancellationToken);

        var paginatedPatients = patients
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToDto)
            .ToList();

        var pagedResult = new PagedResult<PatientDto>(paginatedPatients, totalCount, page, pageSize);
        return Result<PagedResult<PatientDto>>.Success(pagedResult);
    }

    public async Task<Result<PatientDto>> CreateAsync(CreatePatientRequest request, CancellationToken cancellationToken = default)
    {
        // Check for duplicate phone number within the same tenant
        var existingPatient = await _repository.FindAsync(
            p => p.PhoneNumber == request.PhoneNumber,
            cancellationToken);

        if (existingPatient.Any())
        {
            return Result<PatientDto>.Failure(
                Error.Conflict("A patient with this phone number already exists."));
        }

        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantContext.TenantId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email,
            DateOfBirth = request.DateOfBirth,
            Address = request.Address,
            PrimaryBranchId = request.PrimaryBranchId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(patient, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<PatientDto>.Success(MapToDto(patient));
    }

    public async Task<Result<PatientDto>> UpdateAsync(Guid id, UpdatePatientRequest request, CancellationToken cancellationToken = default)
    {
        var patient = await _repository.GetByIdAsync(id, cancellationToken);

        if (patient == null)
        {
            return Result<PatientDto>.Failure(Error.NotFound("Patient", id));
        }

        // Check for duplicate phone number within the same tenant (excluding current patient)
        var existingPatient = await _repository.FindAsync(
            p => p.PhoneNumber == request.PhoneNumber && p.Id != id,
            cancellationToken);

        if (existingPatient.Any())
        {
            return Result<PatientDto>.Failure(
                Error.Conflict("A patient with this phone number already exists."));
        }

        patient.FirstName = request.FirstName;
        patient.LastName = request.LastName;
        patient.PhoneNumber = request.PhoneNumber;
        patient.Email = request.Email;
        patient.DateOfBirth = request.DateOfBirth;
        patient.Address = request.Address;
        patient.PrimaryBranchId = request.PrimaryBranchId;
        patient.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(patient, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<PatientDto>.Success(MapToDto(patient));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var patient = await _repository.GetByIdAsync(id, cancellationToken);

        if (patient == null)
        {
            return Result.Failure(Error.NotFound("Patient", id));
        }

        await _repository.DeleteAsync(patient, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static PatientDto MapToDto(Patient patient) => new(
        patient.Id,
        patient.TenantId,
        patient.FirstName,
        patient.LastName,
        patient.FullName,
        patient.PhoneNumber,
        patient.Email,
        patient.DateOfBirth,
        patient.Address,
        patient.PrimaryBranchId,
        patient.CreatedAt,
        patient.UpdatedAt);
}
