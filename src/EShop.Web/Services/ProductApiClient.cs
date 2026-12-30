using System.Net;
using System.Net.Http.Json;
using EShop.Web.Models;

namespace EShop.Web.Services;

public class ProductApiClient(HttpClient httpClient)
{
    private const string ProductsEndpoint = "/api/products";

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await httpClient.GetFromJsonAsync<List<Product>>(ProductsEndpoint, cancellationToken);
        return products ?? throw new InvalidOperationException("The product service returned an empty response.");
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"{ProductsEndpoint}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The product service returned an empty response.");
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(ProductsEndpoint, product, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The product service returned an empty response.");
    }

    public async Task<bool> UpdateAsync(int id, Product product, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"{ProductsEndpoint}/{id}", product, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"{ProductsEndpoint}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}
