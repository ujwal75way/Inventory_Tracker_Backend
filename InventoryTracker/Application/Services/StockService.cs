using InventoryTracker.Application.DTO;
using InventoryTracker.Application.DTOs;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Domain.Entities;
using InventoryTracker.Domain.Enums;

namespace InventoryTracker.Application.Services
{
    public class StockService : IStockService
    {
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IStockMovementRepository _movementRepo;

        public StockService(
            IInventoryRepository inventoryRepo,
            IStockMovementRepository movementRepo)
        {
            _inventoryRepo = inventoryRepo;
            _movementRepo = movementRepo;
        }

        public async Task ProcessStockAsync(StockRequestDto dto, int userId)
        {
            if (dto.Quantity <= 0)
                throw new Exception("Quantity must be greater than zero");

            if (dto.MovementType == StockMovementType.StockIn)
            {
                await HandleStockIn(dto, userId);
            }
            else if (dto.MovementType == StockMovementType.StockOut)
            {
                await HandleStockOut(dto, userId);
            }
            else if (dto.MovementType == StockMovementType.Transfer)
            {
                await HandleTransfer(dto, userId);
            }
        }
        


        
        private async Task HandleStockIn(StockRequestDto dto, int userId)
        {
            var inventory = await _inventoryRepo.GetAsync(dto.ProductId, dto.WarehouseId);

            if (inventory == null)
            {
                inventory = new Inventory
                {
                    ProductId = dto.ProductId,
                    WarehouseId = dto.WarehouseId,
                    Quantity = dto.Quantity
                };

                await _inventoryRepo.AddAsync(inventory);
            }
            else
            {
                inventory.Quantity += dto.Quantity;
            }

            await _movementRepo.AddAsync(new StockMovement
            {
                ProductId = dto.ProductId,
                ToWarehouseId = dto.WarehouseId,
                Quantity = dto.Quantity,
                MovementType = StockMovementType.StockIn,
                CreatedByUserId = userId
            });

            await _inventoryRepo.SaveChangesAsync();
        }
        

        private async Task HandleStockOut(StockRequestDto dto, int userId)
        {
            var inventory = await _inventoryRepo.GetAsync(dto.ProductId, dto.WarehouseId);

            if (inventory == null || inventory.Quantity < dto.Quantity)
                throw new Exception("Insufficient stock");

            inventory.Quantity -= dto.Quantity;

            await _movementRepo.AddAsync(new StockMovement
            {
                ProductId = dto.ProductId,
                FromWarehouseId = dto.WarehouseId,
                Quantity = dto.Quantity,
                MovementType = StockMovementType.StockOut,
                CreatedByUserId = userId
            });

            await _inventoryRepo.SaveChangesAsync();
        }

        private async Task HandleTransfer(StockRequestDto dto, int userId)
        {
            if (!dto.TargetWarehouseId.HasValue)
                throw new Exception("Target warehouse required");

            var source = await _inventoryRepo.GetAsync(dto.ProductId, dto.WarehouseId);

            if (source == null || source.Quantity < dto.Quantity)
                throw new Exception("Insufficient stock");

            source.Quantity -= dto.Quantity;

            var target = await _inventoryRepo.GetAsync(dto.ProductId, dto.TargetWarehouseId.Value);

            if (target == null)
            {
                target = new Inventory
                {
                    ProductId = dto.ProductId,
                    WarehouseId = dto.TargetWarehouseId.Value,
                    Quantity = dto.Quantity
                };

                await _inventoryRepo.AddAsync(target);
            }
            else
            {
                target.Quantity += dto.Quantity;
            }

            await _movementRepo.AddAsync(new StockMovement
            {
                ProductId = dto.ProductId,
                FromWarehouseId = dto.WarehouseId,
                ToWarehouseId = dto.TargetWarehouseId,
                Quantity = dto.Quantity,
                MovementType = StockMovementType.Transfer,
                CreatedByUserId = userId
            });

            await _inventoryRepo.SaveChangesAsync();
        }
        
        public async Task<VendorPerformanceDto> GetVendorPerformanceAsync(int vendorUserId)
        {
            var movements = await _movementRepo.GetAllAsync(); // Needs optimization for real app
            var vendorMovements = movements.Where(m => m.Product.VendorUserId == vendorUserId).ToList();

            return new VendorPerformanceDto
            {
                TotalMovements = vendorMovements.Count,
                TotalStockIn = vendorMovements.Count(m => m.MovementType == StockMovementType.StockIn),
                TotalStockOut = vendorMovements.Count(m => m.MovementType == StockMovementType.StockOut)
            };
        }

        public async Task<List<StockMovementDto>> GetRecentMovementsAsync()
        {
            var movements = await _movementRepo.GetAllAsync();
            
            return movements.OrderByDescending(m => m.CreatedAt)
                .Take(10)
                .Select(m => new StockMovementDto
                {
                    Id = m.Id,
                    ProductId = m.ProductId,
                    ProductName = m.Product.Name,
                    SKU = m.Product.SKU,
                    WarehouseId = m.MovementType == StockMovementType.StockOut ? m.FromWarehouseId!.Value : m.ToWarehouseId!.Value,
                    WarehouseName = m.MovementType == StockMovementType.StockOut ? m.FromWarehouse!.Name : m.ToWarehouse!.Name,
                    TargetWarehouseId = m.ToWarehouseId,
                    TargetWarehouseName = m.ToWarehouse?.Name,
                    Quantity = m.Quantity,
                    MovementType = m.MovementType.ToString(),
                    CreatedAt = m.CreatedAt,
                    CreatedBy = m.CreatedByUser.Name
                })
                .ToList();
        }
    }
}
