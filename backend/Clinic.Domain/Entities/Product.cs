using Clinic.Domain.Common;

namespace Clinic.Domain.Entities;

/// <summary>
/// Represents a product or service offered by the clinic.
/// </summary>
public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsService { get; set; } = false;
    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }
}
