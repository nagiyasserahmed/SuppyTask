namespace Suppy.Core.Models;

public class ProductUpdateMessage {
    public required string TenantId { get; set; }
    public required string BatchId { get; set; }
    public required List<ProductItemDto> Items { get; set; }
}

public class ProductItemDto {
    public required string ItemId { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}