using Microsoft.EntityFrameworkCore;
using Clinic.Application.Tenants;
using Clinic.Infrastructure.Persistence;

namespace Clinic.Tests;

/// <summary>
/// Base class for unit tests with common setup.
/// </summary>
public abstract class TestBase : IDisposable
{
    protected readonly Guid TestTenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    protected readonly Guid TestBranchId = Guid.Parse("00000000-0000-0000-0001-000000000001");

    private readonly List<ClinicDbContext> _contexts = new();

    /// <summary>
    /// Creates a new DbContext instance with a fresh in-memory database.
    /// </summary>
    protected ClinicDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ClinicDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var tenantContext = new TestTenantContext(TestTenantId);
        var context = new ClinicDbContext(options, tenantContext);
        _contexts.Add(context);
        return context;
    }

    public void Dispose()
    {
        foreach (var context in _contexts)
        {
            context.Dispose();
        }
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Test implementation of ITenantContext.
/// </summary>
public class TestTenantContext : ITenantContext
{
    public Guid TenantId { get; private set; }
    public bool HasTenant => TenantId != Guid.Empty;

    public TestTenantContext(Guid tenantId)
    {
        TenantId = tenantId;
    }

    public void SetTenant(Guid tenantId)
    {
        TenantId = tenantId;
    }
}
