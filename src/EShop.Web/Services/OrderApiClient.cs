using System.Net.Http.Json;
using EShop.Web.Models;

namespace EShop.Web.Services;

public class OrderApiClient(HttpClient httpClient)
{
    private const string OrdersEndpoint = "/api/orders";

    public async Task<Order> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(OrdersEndpoint, request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Order>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The order service returned an empty response.");
    }
}
