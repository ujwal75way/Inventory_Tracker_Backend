namespace InventoryTracker.Application.DTOs
{
    public class StockMovementHistoryDto
    {
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;

        public string MovementType { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string? FromWarehouse { get; set; }
        public string? ToWarehouse { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}