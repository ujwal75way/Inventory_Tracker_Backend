using System.Collections.Generic;

namespace InventoryTracker.Application.DTO
{
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int ReorderLevel { get; set; }
        public int VendorUserId { get; set; }
        public List<InventoryStockDto> Inventories { get; set; } = new List<InventoryStockDto>();
    }

    public class InventoryStockDto
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public bool IsLowStock { get; set; }
        public bool IsOutOfStock { get; set; }
    }
}
