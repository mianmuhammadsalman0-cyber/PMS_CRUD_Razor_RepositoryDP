using Lab16_Dependency_Injection.Repositories;
using Lab16_Dependency_Injection.Services;

Console.WriteLine("=== Lab 16: Dependency Injection (E-Commerce Product Example) ===");
Console.WriteLine();

// Manual DI / Composition Root: create dependency and inject it.
IProductRepository sqlRepo = new SqlProductRepository();
ProductService service = new ProductService(sqlRepo); // constructor injection

Console.WriteLine("Using SQL repository:");
service.ShowProducts();
service.CreateProduct(3, "Keyboard", 4500m);

Console.WriteLine();
Console.WriteLine("Swapping dependency with InMemory repository (no change in ProductService):");
IProductRepository memoryRepo = new InMemoryProductRepository();
ProductService testService = new ProductService(memoryRepo); // inject different implementation
testService.CreateProduct(101, "Test Product", 99m);
testService.ShowProducts();

Console.WriteLine();
Console.WriteLine("Dependency Injection demo complete.");
