
using InventoryTracker.Application.DTO;
using InventoryTracker.Domain.Entities;

namespace InventoryTracker.Application.Interfaces
{
    public interface IWarehouseService
    {
        Task<List<Warehouse>> GetAllAsync();
        Task CreateAsync(WarehouseDto dto);
    }
}