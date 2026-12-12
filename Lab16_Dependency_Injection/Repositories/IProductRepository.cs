using Lab16_Dependency_Injection.Models;

namespace Lab16_Dependency_Injection.Repositories;

// Abstraction: high-level code depends on this interface, not a concrete class.
public interface IProductRepository
{
    List<Product> GetAll();
    void Add(Product product);
}
