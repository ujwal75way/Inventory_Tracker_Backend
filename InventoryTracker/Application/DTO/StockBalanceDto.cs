namespace InventoryTracker.Application.DTOs
{
    public class StockBalanceDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;

        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;

        public int AvailableQuantity { get; set; }
    }
}