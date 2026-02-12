using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Clinic.Application.Common;
using Clinic.Application.Patients;
using Clinic.Application.Patients.DTOs;
using Clinic.WebApi.Controllers;

namespace Clinic.Tests.Controllers;

public class PatientsControllerTests
{
    private readonly Mock<IPatientService> _patientServiceMock;
    private readonly PatientsController _controller;
    private readonly Guid _testTenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public PatientsControllerTests()
    {
        _patientServiceMock = new Mock<IPatientService>();
        _controller = new PatientsController(_patientServiceMock.Object);
    }

    #region GetAll Tests

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithPatients()
    {
        // Arrange
        var patients = new List<PatientDto>
        {
            CreatePatientDto(Guid.NewGuid(), "John", "Doe", "0812345678"),
            CreatePatientDto(Guid.NewGuid(), "Jane", "Smith", "0898765432")
        };
        var pagedResult = new PagedResult<PatientDto>(patients, 2, 1, 10);
        var result = Result<PagedResult<PatientDto>>.Success(pagedResult);

        _patientServiceMock
            .Setup(x => x.GetAllAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetAll(1, 10);

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var returnedResult = okResult.Value.Should().BeOfType<PagedResult<PatientDto>>().Subject;
        returnedResult.Items.Should().HaveCount(2);
        returnedResult.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetAll_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var patients = new List<PatientDto>
        {
            CreatePatientDto(Guid.NewGuid(), "John", "Doe", "0812345678")
        };
        var pagedResult = new PagedResult<PatientDto>(patients, 15, 2, 10);
        var result = Result<PagedResult<PatientDto>>.Success(pagedResult);

        _patientServiceMock
            .Setup(x => x.GetAllAsync(2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetAll(2, 10);

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var returnedResult = okResult.Value.Should().BeOfType<PagedResult<PatientDto>>().Subject;
        returnedResult.Page.Should().Be(2);
        returnedResult.TotalPages.Should().Be(2);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public async Task GetById_ExistingPatient_ReturnsOkResult()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var patient = CreatePatientDto(patientId, "John", "Doe", "0812345678");
        var result = Result<PatientDto>.Success(patient);

        _patientServiceMock
            .Setup(x => x.GetByIdAsync(patientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetById(patientId, CancellationToken.None);

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var returnedPatient = okResult.Value.Should().BeOfType<PatientDto>().Subject;
        returnedPatient.Id.Should().Be(patientId);
        returnedPatient.FirstName.Should().Be("John");
    }

    [Fact]
    public async Task GetById_NonExistingPatient_ReturnsNotFound()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var result = Result<PatientDto>.Failure(Error.NotFound("Patient", patientId));

        _patientServiceMock
            .Setup(x => x.GetByIdAsync(patientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetById(patientId, CancellationToken.None);

        // Assert
        actionResult.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region Create Tests

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedResult()
    {
        // Arrange
        var request = new CreatePatientRequest(
            "John", "Doe", "0812345678", "john@example.com", null, "123 Main St", null);
        var patientId = Guid.NewGuid();
        var patient = CreatePatientDto(patientId, "John", "Doe", "0812345678");
        var result = Result<PatientDto>.Success(patient);

        _patientServiceMock
            .Setup(x => x.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = actionResult.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(_controller.GetById));
        var returnedPatient = createdResult.Value.Should().BeOfType<PatientDto>().Subject;
        returnedPatient.FirstName.Should().Be("John");
    }

    [Fact]
    public async Task Create_DuplicatePhoneNumber_ReturnsConflict()
    {
        // Arrange
        var request = new CreatePatientRequest(
            "John", "Doe", "0812345678", null, null, null, null);
        var result = Result<PatientDto>.Failure(
            Error.Conflict("A patient with this phone number already exists."));

        _patientServiceMock
            .Setup(x => x.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.Create(request, CancellationToken.None);

        // Assert
        actionResult.Should().BeOfType<ConflictObjectResult>();
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_ExistingPatient_ReturnsOkResult()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var request = new UpdatePatientRequest(
            "John", "Updated", "0812345678", "john@example.com", null, "456 New St", null);
        var patient = CreatePatientDto(patientId, "John", "Updated", "0812345678");
        var result = Result<PatientDto>.Success(patient);

        _patientServiceMock
            .Setup(x => x.UpdateAsync(patientId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.Update(patientId, request, CancellationToken.None);

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var returnedPatient = okResult.Value.Should().BeOfType<PatientDto>().Subject;
        returnedPatient.LastName.Should().Be("Updated");
    }

    [Fact]
    public async Task Update_NonExistingPatient_ReturnsNotFound()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var request = new UpdatePatientRequest(
            "John", "Doe", "0812345678", null, null, null, null);
        var result = Result<PatientDto>.Failure(Error.NotFound("Patient", patientId));

        _patientServiceMock
            .Setup(x => x.UpdateAsync(patientId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.Update(patientId, request, CancellationToken.None);

        // Assert
        actionResult.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region Delete Tests

    [Fact]
    public async Task Delete_ExistingPatient_ReturnsNoContent()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var result = Result.Success();

        _patientServiceMock
            .Setup(x => x.DeleteAsync(patientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.Delete(patientId, CancellationToken.None);

        // Assert
        actionResult.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_NonExistingPatient_ReturnsNotFound()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var result = Result.Failure(Error.NotFound("Patient", patientId));

        _patientServiceMock
            .Setup(x => x.DeleteAsync(patientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.Delete(patientId, CancellationToken.None);

        // Assert
        actionResult.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region Helper Methods

    private PatientDto CreatePatientDto(Guid id, string firstName, string lastName, string phoneNumber)
    {
        return new PatientDto(
            id,
            _testTenantId,
            firstName,
            lastName,
            $"{firstName} {lastName}",
            phoneNumber,
            null,
            null,
            null,
            null,
            DateTime.UtcNow,
            null);
    }

    #endregion
}
