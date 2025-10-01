using System.Collections;
using System.Net;
using Azure;
using Azure.Data.Tables;

namespace IceTask2.Services.Storage;

public class TableService {
    private TableServiceClient _client;

    public TableService(TableServiceClient client) {
        _client = client;
    }

    public void CreateTable(string tableName, bool throwIfExists = true) {
        var response = _client.CreateTableIfNotExists(tableName);
        if (throwIfExists && response.GetRawResponse().Status == (int)HttpStatusCode.Conflict) {
            throw new TableExistsException(tableName);
        }
    }

    public void DeleteTable(string tableName) {
        var response = _client.DeleteTable(tableName);
        if (response.IsError) {
            throw new Exception("Could not delete table");
        }
    }

    public void PostData(string tableName, ITableEntity entity) {
        var tableClient = _client.GetTableClient(tableName);
        tableClient.AddEntityAsync(entity).Wait();
        
        
    }

    public T GetEntity<T>(string tableName, string rowkey, string partitionkey) where T : class, ITableEntity {
        var tableClient = _client.GetTableClient(tableName);
        return tableClient.GetEntity<T>(partitionkey, rowkey);
    }

    public void RemoveEntity(string tableName, string rowkey, string partitionkey) {
        var tableClient = _client.GetTableClient(tableName);
        tableClient.DeleteEntity(rowkey, partitionkey);
    }

    public Pageable<T> GetEntitiesInPartition<T>(string tableName, string partitionkey) where T : class, ITableEntity {
        var tableClient = _client.GetTableClient(tableName);
        return tableClient.Query<T>(entity => entity.PartitionKey == partitionkey);
    }

    public class TableExistsException : Exception {
        public override IDictionary Data => _internalProps;

        private readonly TableExistsExceptionDataProps _internalProps;

        public TableExistsException(string tableName) : base($"Could not create {tableName} as it exists.") {
            _internalProps = new TableExistsExceptionDataProps(tableName);
        }

        private class TableExistsExceptionDataProps : Dictionary<string, string> {
            public TableExistsExceptionDataProps(string tableName) {
                this.Add("TableName", tableName);
            }
        }
    }
}