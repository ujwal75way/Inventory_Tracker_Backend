using InventoryTracker.Domain.Entities;

namespace InventoryTracker.Application.Interfaces
{
    public interface IStockMovementRepository
    {
        
        
        Task AddAsync(StockMovement movement);
        Task<List<StockMovement>> GetAllAsync();
        
        Task SaveChangesAsync();
    }
}