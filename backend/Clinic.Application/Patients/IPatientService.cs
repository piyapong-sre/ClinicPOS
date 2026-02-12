using Clinic.Application.Common;
using Clinic.Application.Patients.DTOs;

namespace Clinic.Application.Patients;

public interface IPatientService
{
    Task<Result<PatientDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<PatientDto>>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<PatientDto>> CreateAsync(CreatePatientRequest request, CancellationToken cancellationToken = default);
    Task<Result<PatientDto>> UpdateAsync(Guid id, UpdatePatientRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
