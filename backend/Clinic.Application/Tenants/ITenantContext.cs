namespace Clinic.Application.Tenants;

/// <summary>
/// Service for accessing the current tenant context.
/// </summary>
public interface ITenantContext
{
    Guid TenantId { get; }
    bool HasTenant { get; }
    void SetTenant(Guid tenantId);
}

/// <summary>
/// Default implementation of tenant context using AsyncLocal for request-scoped data.
/// </summary>
public class TenantContext : ITenantContext
{
    private static readonly AsyncLocal<Guid?> _currentTenantId = new();

    public Guid TenantId => _currentTenantId.Value ?? throw new InvalidOperationException("Tenant context not set.");
    public bool HasTenant => _currentTenantId.Value.HasValue;

    public void SetTenant(Guid tenantId)
    {
        _currentTenantId.Value = tenantId;
    }
}
