using System.Net;
using System.Net.Http.Json;
using EShop.Web.Models;

namespace EShop.Web.Services;

public class CustomerApiClient(HttpClient httpClient)
{
    private const string CustomersEndpoint = "/api/customers";

    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = await httpClient.GetFromJsonAsync<List<Customer>>(CustomersEndpoint, cancellationToken);
        return customers ?? throw new InvalidOperationException("The customer service returned an empty response.");
    }

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"{CustomersEndpoint}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Customer>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The customer service returned an empty response.");
    }

    public async Task<Customer> CreateAsync(CustomerRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(CustomersEndpoint, request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Customer>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The customer service returned an empty response.");
    }

    public async Task<bool> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"{CustomersEndpoint}/{id}", request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"{CustomersEndpoint}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}
