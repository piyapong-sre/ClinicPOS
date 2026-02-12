using Microsoft.AspNetCore.Mvc;
using Clinic.Application.Auth;
using Clinic.Application.Patients;
using Clinic.Application.Patients.DTOs;
using Clinic.WebApi.Filters;

namespace Clinic.WebApi.Controllers;

/// <summary>
/// API endpoints for patient management.
/// </summary>
[RequireAuthentication]
public class PatientsController : BaseApiController
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    /// <summary>
    /// Get all patients with pagination.
    /// </summary>
    [HttpGet]
    [RequirePermission(Permissions.PatientsView)]
    [ProducesResponseType(typeof(IEnumerable<PatientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _patientService.GetAllAsync(page, pageSize, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Get a patient by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [RequirePermission(Permissions.PatientsView)]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _patientService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Create a new patient.
    /// </summary>
    [HttpPost]
    [RequirePermission(Permissions.PatientsCreate)]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreatePatientRequest request, CancellationToken cancellationToken)
    {
        var result = await _patientService.CreateAsync(request, cancellationToken);
        return HandleCreatedResult(result, nameof(GetById), new { id = result.Value?.Id });
    }

    /// <summary>
    /// Update an existing patient.
    /// </summary>
    [HttpPut("{id:guid}")]
    [RequirePermission(Permissions.PatientsEdit)]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePatientRequest request, CancellationToken cancellationToken)
    {
        var result = await _patientService.UpdateAsync(id, request, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Delete a patient (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [RequirePermission(Permissions.PatientsDelete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _patientService.DeleteAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
