using Lab16_Dependency_Injection.Models;
using Lab16_Dependency_Injection.Repositories;

namespace Lab16_Dependency_Injection.Services;

// High-level class depends on abstraction (IProductRepository).
// Dependency is injected through the constructor (Constructor Injection).
public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository; // dependency injected from outside
    }

    public void ShowProducts()
    {
        List<Product> products = _repository.GetAll();
        foreach (Product p in products)
        {
            Console.WriteLine($"  - {p.Id}: {p.Name} (Rs. {p.Price:N2})");
        }
    }

    public void CreateProduct(int id, string name, decimal price)
    {
        _repository.Add(new Product { Id = id, Name = name, Price = price });
    }
}
