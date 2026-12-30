namespace EShop.ApiService.Models;

public sealed record CustomerOperationResult
{
    public Customer? Customer { get; init; }
    public string? ValidationError { get; init; }
    public bool NotFound { get; init; }

    public static CustomerOperationResult Success(Customer customer) => new() { Customer = customer };

    public static CustomerOperationResult Invalid(string message) => new() { ValidationError = message };

    public static CustomerOperationResult Missing() => new() { NotFound = true };
}
