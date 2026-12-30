using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public interface IOrderService
{
    Task<OrderCreationResult> CreateOrderAsync(CreateOrderRequest request);
}
