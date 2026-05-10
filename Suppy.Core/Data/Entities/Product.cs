namespace Suppy.Core.Data.Entities;

public class Product {
    public int Id { get; set; }
    public required string TenantId { get; set; }
    public required string ItemId { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}