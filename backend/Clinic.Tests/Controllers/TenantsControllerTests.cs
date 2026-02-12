using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Clinic.Domain.Entities;
using Clinic.WebApi.Controllers;

namespace Clinic.Tests.Controllers;

public class TenantsControllerTests : TestBase
{
    #region GetAll Tests

    [Fact]
    public async Task GetAll_ReturnsTenants_WhenTenantsExist()
    {
        // Arrange
        using var context = CreateDbContext();
        await SeedTenants(context);

        var controller = new TenantsController(context);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var tenants = okResult.Value.Should().BeAssignableTo<IEnumerable<Tenant>>().Subject;
        tenants.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoTenants()
    {
        // Arrange
        using var context = CreateDbContext();
        var controller = new TenantsController(context);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var tenants = okResult.Value.Should().BeAssignableTo<IEnumerable<Tenant>>().Subject;
        tenants.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_FiltersInactiveTenants()
    {
        // Arrange
        using var context = CreateDbContext();
        await SeedTenantsWithInactive(context);

        var controller = new TenantsController(context);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var tenants = okResult.Value.Should().BeAssignableTo<IEnumerable<Tenant>>().Subject;
        tenants.Should().HaveCount(2); // Only active tenants
        tenants.Should().OnlyContain(t => t.IsActive);
    }

    #endregion

    #region Create Tests

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedResult()
    {
        // Arrange
        using var context = CreateDbContext();
        var controller = new TenantsController(context);
        var request = new CreateTenantRequest("New Clinic", "newclinic");

        // Act
        var result = await controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(controller.GetAll));

        var tenant = createdResult.Value.Should().BeOfType<Tenant>().Subject;
        tenant.Name.Should().Be("New Clinic");
        tenant.Subdomain.Should().Be("newclinic");
        tenant.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Create_SetsCorrectProperties()
    {
        // Arrange
        using var context = CreateDbContext();
        var controller = new TenantsController(context);
        var request = new CreateTenantRequest("Test Clinic", "testclinic");

        // Act
        var result = await controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var tenant = createdResult.Value.Should().BeOfType<Tenant>().Subject;

        tenant.Id.Should().NotBeEmpty();
        tenant.Name.Should().Be("Test Clinic");
        tenant.Subdomain.Should().Be("testclinic");
        tenant.IsActive.Should().BeTrue();
        tenant.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Create_PersistsTenantToDatabase()
    {
        // Arrange
        using var context = CreateDbContext();
        var controller = new TenantsController(context);
        var request = new CreateTenantRequest("Persisted Clinic", "persistedclinic");

        // Act
        await controller.Create(request, CancellationToken.None);

        // Assert
        var savedTenant = context.Tenants.FirstOrDefault(t => t.Subdomain == "persistedclinic");
        savedTenant.Should().NotBeNull();
        savedTenant!.Name.Should().Be("Persisted Clinic");
    }

    #endregion

    #region Helper Methods

    private async Task SeedTenants(Infrastructure.Persistence.ClinicDbContext context)
    {
        var tenants = new List<Tenant>
        {
            new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Clinic One",
                Subdomain = "clinic1",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Clinic Two",
                Subdomain = "clinic2",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Tenants.AddRange(tenants);
        await context.SaveChangesAsync();
    }

    private async Task SeedTenantsWithInactive(Infrastructure.Persistence.ClinicDbContext context)
    {
        var tenants = new List<Tenant>
        {
            new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Active Clinic One",
                Subdomain = "active1",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Active Clinic Two",
                Subdomain = "active2",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Inactive Clinic",
                Subdomain = "inactive",
                IsActive = false,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Tenants.AddRange(tenants);
        await context.SaveChangesAsync();
    }

    #endregion
}
