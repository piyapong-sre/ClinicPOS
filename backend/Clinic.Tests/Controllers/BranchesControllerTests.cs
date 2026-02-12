using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Clinic.Application.Auth;
using Clinic.Domain.Entities;
using Clinic.Infrastructure.Persistence;
using Clinic.WebApi.Controllers;

namespace Clinic.Tests.Controllers;

public class BranchesControllerTests : TestBase
{
    private readonly Mock<ICurrentUser> _currentUserMock;
    private readonly Guid _testTenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private readonly Guid _testBranchId = Guid.Parse("00000000-0000-0000-0000-000000000002");

    public BranchesControllerTests()
    {
        _currentUserMock = new Mock<ICurrentUser>();
        _currentUserMock.Setup(x => x.TenantId).Returns(_testTenantId);
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
    }

    #region GetAll Tests

    [Fact]
    public async Task GetAll_ReturnsBranches_WhenBranchesExist()
    {
        // Arrange
        using var context = CreateDbContext();
        await SeedTenantAndBranches(context);

        var controller = new BranchesController(context, _currentUserMock.Object);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var branches = okResult.Value.Should().BeAssignableTo<IEnumerable<BranchResponse>>().Subject;
        branches.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoBranches()
    {
        // Arrange
        using var context = CreateDbContext();
        await SeedTenantOnly(context);

        var controller = new BranchesController(context, _currentUserMock.Object);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var branches = okResult.Value.Should().BeAssignableTo<IEnumerable<BranchResponse>>().Subject;
        branches.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_FiltersInactiveBranches()
    {
        // Arrange
        using var context = CreateDbContext();
        await SeedTenantAndBranches(context, includeInactive: true);

        var controller = new BranchesController(context, _currentUserMock.Object);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var branches = okResult.Value.Should().BeAssignableTo<IEnumerable<BranchResponse>>().Subject;
        branches.Should().HaveCount(2); // Only active branches
    }

    [Fact]
    public async Task GetAll_FiltersOtherTenantBranches()
    {
        // Arrange
        using var context = CreateDbContext();
        await SeedMultipleTenantBranches(context);

        var controller = new BranchesController(context, _currentUserMock.Object);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var branches = okResult.Value.Should().BeAssignableTo<IEnumerable<BranchResponse>>().Subject;
        branches.Should().HaveCount(2); // Only current tenant's branches
    }

    #endregion

    #region GetRoles Tests

    [Fact]
    public async Task GetRoles_ReturnsAllRoles()
    {
        // Arrange
        using var context = CreateDbContext();
        await SeedRoles(context);

        var controller = new BranchesController(context, _currentUserMock.Object);

        // Act
        var result = await controller.GetRoles(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var roles = okResult.Value.Should().BeAssignableTo<IEnumerable<RoleResponse>>().Subject;
        roles.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetRoles_ReturnsEmptyList_WhenNoRoles()
    {
        // Arrange
        using var context = CreateDbContext();

        var controller = new BranchesController(context, _currentUserMock.Object);

        // Act
        var result = await controller.GetRoles(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var roles = okResult.Value.Should().BeAssignableTo<IEnumerable<RoleResponse>>().Subject;
        roles.Should().BeEmpty();
    }

    #endregion

    #region Helper Methods

    private async Task SeedTenantOnly(ClinicDbContext context)
    {
        var tenant = new Tenant
        {
            Id = _testTenantId,
            Name = "Test Clinic",
            Subdomain = "test",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();
    }

    private async Task SeedTenantAndBranches(ClinicDbContext context, bool includeInactive = false)
    {
        var tenant = new Tenant
        {
            Id = _testTenantId,
            Name = "Test Clinic",
            Subdomain = "test",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var branches = new List<Branch>
        {
            new Branch
            {
                Id = _testBranchId,
                TenantId = _testTenantId,
                Name = "Main Branch",
                Address = "123 Main St",
                Phone = "555-0001",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Branch
            {
                Id = Guid.NewGuid(),
                TenantId = _testTenantId,
                Name = "Second Branch",
                Address = "456 Second St",
                Phone = "555-0002",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        if (includeInactive)
        {
            branches.Add(new Branch
            {
                Id = Guid.NewGuid(),
                TenantId = _testTenantId,
                Name = "Inactive Branch",
                Address = "789 Inactive St",
                Phone = "555-0003",
                IsActive = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        context.Tenants.Add(tenant);
        context.Branches.AddRange(branches);
        await context.SaveChangesAsync();
    }

    private async Task SeedMultipleTenantBranches(ClinicDbContext context)
    {
        var otherTenantId = Guid.NewGuid();

        var tenants = new List<Tenant>
        {
            new Tenant
            {
                Id = _testTenantId,
                Name = "Test Clinic",
                Subdomain = "test",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Tenant
            {
                Id = otherTenantId,
                Name = "Other Clinic",
                Subdomain = "other",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        var branches = new List<Branch>
        {
            // Current tenant branches
            new Branch
            {
                Id = _testBranchId,
                TenantId = _testTenantId,
                Name = "Main Branch",
                Address = "123 Main St",
                Phone = "555-0001",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Branch
            {
                Id = Guid.NewGuid(),
                TenantId = _testTenantId,
                Name = "Second Branch",
                Address = "456 Second St",
                Phone = "555-0002",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            // Other tenant branches
            new Branch
            {
                Id = Guid.NewGuid(),
                TenantId = otherTenantId,
                Name = "Other Branch",
                Address = "999 Other St",
                Phone = "555-9999",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Tenants.AddRange(tenants);
        context.Branches.AddRange(branches);
        await context.SaveChangesAsync();
    }

    private async Task SeedRoles(ClinicDbContext context)
    {
        var roles = new List<Role>
        {
            new Role
            {
                Id = Guid.NewGuid(),
                Name = "Admin",
                Description = "Full system access",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = Guid.NewGuid(),
                Name = "User",
                Description = "Standard user access",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = Guid.NewGuid(),
                Name = "Viewer",
                Description = "Read-only access",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Roles.AddRange(roles);
        await context.SaveChangesAsync();
    }

    #endregion
}
