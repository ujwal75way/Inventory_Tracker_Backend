using InventoryTracker.Domain.Entities;

namespace InventoryTracker.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetByVendorAsync(int vendorUserId);
        Task<List<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task SaveChangesAsync();
        
        Task<Product?> GetBySkuAsync(string sku);
        Task<Product?> GetByIdAsync(int id);
        Task UpdateAsync(Product product);
    }
}