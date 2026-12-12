using Lab16_Dependency_Injection.Models;

namespace Lab16_Dependency_Injection.Repositories;

// Concrete implementation 1: simulates SQL/database storage.
public class SqlProductRepository : IProductRepository
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 120000m },
        new Product { Id = 2, Name = "Mouse",  Price = 2500m }
    };

    public List<Product> GetAll()
    {
        Console.WriteLine("[SqlProductRepository] Fetching products from SQL database...");
        return _products;
    }

    public void Add(Product product)
    {
        _products.Add(product);
        Console.WriteLine($"[SqlProductRepository] Saved '{product.Name}' to SQL database.");
    }
}
