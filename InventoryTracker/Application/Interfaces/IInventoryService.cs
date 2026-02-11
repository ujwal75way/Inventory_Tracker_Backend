using InventoryTracker.Application.DTO;
using InventoryTracker.Application.DTOs;

namespace InventoryTracker.Application.Interfaces
{
    public interface IInventoryService
    {
        Task<List<InventoryViewDto>> GetAllAsync(string? search = null, bool? lowStock = null, bool? outOfStock = null, int page = 1, int pageSize = 10);

        Task<List<InventoryCategorySummaryDto>> GetCategorySummaryAsync();
        
        Task<List<InventoryVendorSummaryDto>> GetVendorSummaryAsync();
        
        Task<List<LowStockDto>> GetLowStockAsync();

        Task<List<StockBalanceDto>> GetStockBalanceAsync();
        

    }
}