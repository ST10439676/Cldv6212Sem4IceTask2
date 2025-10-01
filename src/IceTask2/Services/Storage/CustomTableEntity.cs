using Azure;
using Azure.Data.Tables;

namespace IceTask2.Services.Storage;

public class CustomTableEntity : ITableEntity {
    
    internal const string DEFAULT_PARTITION_KEY = "ZoneZA";
    
    public string PartitionKey { get; set; } = DEFAULT_PARTITION_KEY;
    public string RowKey { get; set; }
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
}