namespace Suppy.Core.Data.Entities;

public class ProcessedBatch {
    public required string BatchId { get; set; } // Unique GUID from API
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}