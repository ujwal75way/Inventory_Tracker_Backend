namespace InventoryTracker.Application.DTO
{
    public class ProductDto
    {
        public string SKU { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int ReorderLevel { get; set; }
    }
}