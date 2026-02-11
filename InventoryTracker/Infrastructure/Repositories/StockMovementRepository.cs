using InventoryTracker.Api.Infrastructure.Data;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace InventoryTracker.Infrastructure.Repositories
{
    public class StockMovementRepository : IStockMovementRepository
    {
        private readonly AppDbContext _context;

        public StockMovementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(StockMovement movement)
        {
            await _context.StockMovements.AddAsync(movement);
        }

        public async Task<List<StockMovement>> GetAllAsync()
        {
            return await _context.StockMovements
                .Include(m => m.Product)
                .Include(m => m.FromWarehouse)
                .Include(m => m.ToWarehouse)
                .Include(m => m.CreatedByUser)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}