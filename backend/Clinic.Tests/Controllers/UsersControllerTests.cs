using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Clinic.Application.Auth;
using Clinic.Application.Auth.DTOs;
using Clinic.Application.Common;
using Clinic.WebApi.Controllers;

namespace Clinic.Tests.Controllers;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _userServiceMock;
    private readonly Mock<ICurrentUser> _currentUserMock;
    private readonly UsersController _controller;
    private readonly Guid _testTenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private readonly Guid _testRoleId = Guid.Parse("00000000-0000-0000-0000-000000000099");

    public UsersControllerTests()
    {
        _userServiceMock = new Mock<IUserService>();
        _currentUserMock = new Mock<ICurrentUser>();
        _currentUserMock.Setup(x => x.TenantId).Returns(_testTenantId);
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);

        _controller = new UsersController(_userServiceMock.Object, _currentUserMock.Object);
    }

    #region GetAll Tests

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithUsers()
    {
        // Arrange
        var users = new List<UserDto>
        {
            CreateUserDto(Guid.NewGuid(), "admin", "Admin"),
            CreateUserDto(Guid.NewGuid(), "user", "User")
        };
        var result = Result<IReadOnlyList<UserDto>>.Success(users);

        _userServiceMock
            .Setup(x => x.GetAllUsersAsync(_testTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUsers = okResult.Value.Should().BeAssignableTo<IReadOnlyList<UserDto>>().Subject;
        returnedUsers.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_EmptyList_ReturnsEmptyOkResult()
    {
        // Arrange
        var users = new List<UserDto>();
        var result = Result<IReadOnlyList<UserDto>>.Success(users);

        _userServiceMock
            .Setup(x => x.GetAllUsersAsync(_testTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUsers = okResult.Value.Should().BeAssignableTo<IReadOnlyList<UserDto>>().Subject;
        returnedUsers.Should().BeEmpty();
    }

    #endregion

    #region GetById Tests

    [Fact]
    public async Task GetById_ExistingUser_ReturnsOkResult()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = CreateUserDto(userId, "admin", "Admin");
        var result = Result<UserDto>.Success(user);

        _userServiceMock
            .Setup(x => x.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetById(userId, CancellationToken.None);

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUser = okResult.Value.Should().BeOfType<UserDto>().Subject;
        returnedUser.Id.Should().Be(userId);
        returnedUser.Username.Should().Be("admin");
    }

    [Fact]
    public async Task GetById_NonExistingUser_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var result = Result<UserDto>.Failure(Error.NotFound("User", userId));

        _userServiceMock
            .Setup(x => x.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.GetById(userId, CancellationToken.None);

        // Assert
        actionResult.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region Create Tests

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedResult()
    {
        // Arrange
        var request = new CreateUserRequest(
            Username: "newuser",
            Email: "newuser@example.com",
            Password: "Password123!",
            FirstName: "New",
            LastName: "User",
            RoleId: _testRoleId,
            BranchIds: new List<Guid>());
        var userId = Guid.NewGuid();
        var user = CreateUserDto(userId, "newuser", "Admin");
        var result = Result<UserDto>.Success(user);

        _userServiceMock
            .Setup(x => x.CreateUserAsync(_testTenantId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = actionResult.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(_controller.GetById));
    }

    [Fact]
    public async Task Create_DuplicateUsername_ReturnsConflict()
    {
        // Arrange
        var request = new CreateUserRequest(
            Username: "admin",
            Email: "admin@example.com",
            Password: "Password123!",
            FirstName: "Admin",
            LastName: "User",
            RoleId: _testRoleId,
            BranchIds: new List<Guid>());
        var result = Result<UserDto>.Failure(
            Error.Conflict("A user with this username already exists."));

        _userServiceMock
            .Setup(x => x.CreateUserAsync(_testTenantId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.Create(request, CancellationToken.None);

        // Assert
        actionResult.Should().BeOfType<ConflictObjectResult>();
    }

    #endregion

    #region AssignRole Tests

    [Fact]
    public async Task AssignRole_ValidRequest_ReturnsOkResult()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new AssignRoleRequest(_testRoleId);
        var user = CreateUserDto(userId, "testuser", "User");
        var result = Result<UserDto>.Success(user);

        _userServiceMock
            .Setup(x => x.AssignRoleAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.AssignRole(userId, request, CancellationToken.None);

        // Assert
        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUser = okResult.Value.Should().BeOfType<UserDto>().Subject;
        returnedUser.RoleName.Should().Be("User");
    }

    [Fact]
    public async Task AssignRole_NonExistingUser_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new AssignRoleRequest(_testRoleId);
        var result = Result<UserDto>.Failure(Error.NotFound("User", userId));

        _userServiceMock
            .Setup(x => x.AssignRoleAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.AssignRole(userId, request, CancellationToken.None);

        // Assert
        actionResult.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region Helper Methods

    private UserDto CreateUserDto(Guid id, string username, string role)
    {
        return new UserDto(
            Id: id,
            TenantId: _testTenantId,
            Username: username,
            Email: $"{username}@example.com",
            FirstName: "Test",
            LastName: "User",
            RoleName: role,
            Permissions: new List<string> { "PatientsView" }.AsReadOnly(),
            Branches: new List<BranchDto>().AsReadOnly());
    }

    #endregion
}
