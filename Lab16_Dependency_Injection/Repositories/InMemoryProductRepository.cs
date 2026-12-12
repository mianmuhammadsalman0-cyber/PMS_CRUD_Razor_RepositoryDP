using Lab16_Dependency_Injection.Models;

namespace Lab16_Dependency_Injection.Repositories;

// Concrete implementation 2: in-memory storage (useful for testing/demo).
public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public List<Product> GetAll()
    {
        Console.WriteLine("[InMemoryProductRepository] Fetching products from memory...");
        return _products;
    }

    public void Add(Product product)
    {
        _products.Add(product);
        Console.WriteLine($"[InMemoryProductRepository] Saved '{product.Name}' in memory.");
    }
}
