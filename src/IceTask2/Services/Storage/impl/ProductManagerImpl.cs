using Azure.Data.Tables;
using IceTask2.Models;

namespace IceTask2.Services.Storage.impl;

internal class ProductManagerImpl : ProductManager {
    internal const string PRODUCT_TABLE_NAME = "Products2"; 
    private readonly TableService _client;

    public ProductManagerImpl(TableService client) {
        _client = client;
        _client.CreateTable(PRODUCT_TABLE_NAME);
    }
    
    public Product GetProduct(string productName) {
        return _client.GetEntity<Product>(PRODUCT_TABLE_NAME, productName, CustomTableEntity.DEFAULT_PARTITION_KEY);
    }

    public IEnumerable<Product> GetProducts() {
        return _client.GetEntitiesInPartition<Product>(PRODUCT_TABLE_NAME, CustomTableEntity.DEFAULT_PARTITION_KEY);
    }

    public Product CreateProduct(string productName, double price) {
        var product = new Product() {ProductName = productName, Price = price, RowKey = productName};
        _client.PostData(PRODUCT_TABLE_NAME, product);
        return _client.GetEntity<Product>(PRODUCT_TABLE_NAME, productName, CustomTableEntity.DEFAULT_PARTITION_KEY);
    }
}