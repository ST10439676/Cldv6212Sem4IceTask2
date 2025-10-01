using IceTask2.Models;

namespace IceTask2.Services.Storage;

public interface ProductManager {
    
    public Product GetProduct(string productName);
    public IEnumerable<Product> GetProducts();
    public Product CreateProduct(string productName, double price);
    
}