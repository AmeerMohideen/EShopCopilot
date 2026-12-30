using System.Collections.Concurrent;
using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public class ProductService : IProductService
{
    private readonly ConcurrentDictionary<int, Product> _products = new();
    private int _nextId;

    public ProductService()
    {
        var seedProducts = new[]
        {
            new Product
            {
                Id = 1,
                Name = "Wireless Headphones",
                Description = "Over-ear wireless headphones",
                Price = 129.99m,
                ImageUrl = "https://example.com/headphones.jpg"
            },
            new Product
            {
                Id = 2,
                Name = "Smart Watch",
                Description = "Fitness and notification smartwatch",
                Price = 199.99m,
                ImageUrl = "https://example.com/smart-watch.jpg"
            }
        };

        foreach (var product in seedProducts)
        {
            _products[product.Id] = product;
        }

        _nextId = seedProducts.Length;
    }

    public async Task<IReadOnlyCollection<Product>> GetAllAsync()
    {
        await Task.CompletedTask;
        return _products.Values
            .OrderBy(product => product.Id)
            .ToArray();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        await Task.CompletedTask;
        return _products.TryGetValue(id, out var product) ? product : null;
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        await Task.CompletedTask;
        var id = Interlocked.Increment(ref _nextId);
        var createdProduct = new Product
        {
            Id = id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl
        };

        _products[id] = createdProduct;
        return createdProduct;
    }

    public async Task<bool> UpdateProductAsync(int id, Product product)
    {
        await Task.CompletedTask;
        if (!_products.TryGetValue(id, out var existingProduct))
        {
            return false;
        }

        var updatedProduct = new Product
        {
            Id = id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl
        };

        return _products.TryUpdate(id, updatedProduct, existingProduct);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        await Task.CompletedTask;
        return _products.TryRemove(id, out _);
    }
}
