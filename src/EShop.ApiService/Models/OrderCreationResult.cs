namespace EShop.ApiService.Models;

public sealed record OrderCreationResult
{
    public Order? Order { get; init; }
    public string? ValidationError { get; init; }
    public int? MissingProductId { get; init; }

    public static OrderCreationResult Success(Order order) => new() { Order = order };

    public static OrderCreationResult Invalid(string message) => new() { ValidationError = message };

    public static OrderCreationResult ProductNotFound(int productId) => new() { MissingProductId = productId };
}
