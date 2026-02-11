using InventoryTracker.Domain.Entities;

namespace InventoryTracker.Application.Interfaces
{
    public interface IInventoryRepository
    {
        Task<Inventory?> GetAsync(int productId, int warehouseId);
        Task AddAsync(Inventory inventory);
        Task<List<Inventory>> GetAllWithDetailsAsync();
        Task SaveChangesAsync();
    }
}