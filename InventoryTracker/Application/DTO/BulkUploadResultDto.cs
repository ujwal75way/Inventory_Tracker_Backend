namespace InventoryTracker.Application.DTO
{
    public class BulkUploadResultDto
    {
        public int TotalRows { get; set; }
        public int Successful { get; set; }
        public int Failed { get; set; }

        public List<RowErrorDto> Errors { get; set; } = new();
    }

    public class RowErrorDto
    {
        public int RowNumber { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}