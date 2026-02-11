using InventoryTracker.Application.DTO;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Domain.Entities;

namespace InventoryTracker.Application.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _repository;

        public WarehouseService(IWarehouseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Warehouse>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task CreateAsync(WarehouseDto dto)
        {
            var warehouse = new Warehouse
            {
                Name = dto.Name,
                Location = dto.Location
            };

            await _repository.AddAsync(warehouse);
            await _repository.SaveChangesAsync();
        }
    }
}