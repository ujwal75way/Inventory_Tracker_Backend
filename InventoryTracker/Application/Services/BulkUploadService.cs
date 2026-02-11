using InventoryTracker.Application.DTO;
using InventoryTracker.Application.DTOs;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Domain.Enums;
using OfficeOpenXml;

namespace InventoryTracker.Application.Services
{
    public class BulkUploadService : IBulkUploadService
    {
        private readonly IProductRepository _productRepo;
        private readonly IWarehouseRepository _warehouseRepo;
        private readonly IStockService _stockService;

        public BulkUploadService(
            IProductRepository productRepo,
            IWarehouseRepository warehouseRepo,
            IStockService stockService)
        {
            _productRepo = productRepo;
            _warehouseRepo = warehouseRepo;
            _stockService = stockService;
        }

        public async Task<BulkUploadResultDto> ProcessExcelAsync(IFormFile file, int userId)
        {
            var result = new BulkUploadResultDto();

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();

            if (worksheet == null || worksheet.Dimension == null)
                return result;

            var rowCount = worksheet.Dimension.Rows;
            result.TotalRows = rowCount - 1;

            var warehouses = (await _warehouseRepo.GetAllAsync())
                .GroupBy(w => w.Name.Trim().ToLower())
                .ToDictionary(g => g.Key, g => g.First());

            for (int row = 2; row <= rowCount; row++)
            {
                try
                {
                    var sku = worksheet.Cells[row, 1].Text?.Trim();
                    var fromWarehouseName = worksheet.Cells[row, 2].Text?.Trim();
                    var toWarehouseName = worksheet.Cells[row, 3].Text?.Trim();
                    var quantityText = worksheet.Cells[row, 4].Text?.Trim();
                    var movementText = worksheet.Cells[row, 5].Text?.Trim();

                    if (string.IsNullOrWhiteSpace(sku))
                        throw new Exception("SKU is required");

                    if (!int.TryParse(quantityText, out int quantity) || quantity <= 0)
                        throw new Exception("Invalid quantity");

                    if (!Enum.TryParse<StockMovementType>(movementText, true, out var movementType))
                        throw new Exception("Invalid movement type");

                    var product = await _productRepo.GetBySkuAsync(sku);
                    if (product == null)
                        throw new Exception($"Product not found: {sku}");

                    if (string.IsNullOrWhiteSpace(fromWarehouseName))
                        throw new Exception("From warehouse is required");

                    if (!warehouses.TryGetValue(fromWarehouseName.ToLower(), out var fromWarehouse))
                        throw new Exception($"From warehouse not found: {fromWarehouseName}");

                    int? targetWarehouseId = null;

                    if (movementType == StockMovementType.Transfer)
                    {
                        if (string.IsNullOrWhiteSpace(toWarehouseName))
                            throw new Exception("To warehouse is required for transfer");

                        if (!warehouses.TryGetValue(toWarehouseName.ToLower(), out var toWarehouse))
                            throw new Exception($"To warehouse not found: {toWarehouseName}");

                        targetWarehouseId = toWarehouse.Id;
                    }

                    var stockRequest = new StockRequestDto
                    {
                        ProductId = product.Id,
                        WarehouseId = fromWarehouse.Id,
                        TargetWarehouseId = targetWarehouseId,
                        Quantity = quantity,
                        MovementType = movementType
                    };

                    await _stockService.ProcessStockAsync(stockRequest, userId);

                    result.Successful++;
                }
                catch (Exception ex)
                {
                    result.Failed++;
                    result.Errors.Add(new RowErrorDto
                    {
                        RowNumber = row,
                        Message = ex.Message
                    });
                }
            }

            return result;
        }
        public byte[] GenerateSampleFile()
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Stock Upload");

            // Headers
            worksheet.Cells[1, 1].Value = "SKU";
            worksheet.Cells[1, 2].Value = "From Warehouse";
            worksheet.Cells[1, 3].Value = "To Warehouse (Transfer Only)";
            worksheet.Cells[1, 4].Value = "Quantity";
            worksheet.Cells[1, 5].Value = "Movement Type (StockIn/StockOut/Transfer)";

            // Sample Data
            worksheet.Cells[2, 1].Value = "SKU001";
            worksheet.Cells[2, 2].Value = "Main Warehouse";
            worksheet.Cells[2, 3].Value = "";
            worksheet.Cells[2, 4].Value = 10;
            worksheet.Cells[2, 5].Value = "StockIn";

            worksheet.Cells.AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}
