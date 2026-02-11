using InventoryTracker.Application.DTO;
using InventoryTracker.Application.DTOs;

namespace InventoryTracker.Application.Interfaces
{
    public interface IStockService
    {
        
        Task ProcessStockAsync(StockRequestDto dto, int userId);
        Task<VendorPerformanceDto> GetVendorPerformanceAsync(int vendorUserId);
        Task<List<StockMovementDto>> GetRecentMovementsAsync();
    }
}