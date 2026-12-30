using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public class CustomerService : ICustomerService
{
    private readonly ConcurrentDictionary<int, Customer> _customers = new();
    private int _nextId;

    public IReadOnlyCollection<Customer> GetAll()
    {
        return _customers.Values
            .OrderBy(customer => customer.Id)
            .ToArray();
    }

    public Customer? GetById(int id)
    {
        return _customers.TryGetValue(id, out var customer) ? customer : null;
    }

    public CustomerOperationResult Create(CustomerRequest request)
    {
        var validationError = Validate(request);
        if (validationError is not null)
        {
            return CustomerOperationResult.Invalid(validationError);
        }

        var customer = CreateCustomer(Interlocked.Increment(ref _nextId), request);
        _customers[customer.Id] = customer;
        return CustomerOperationResult.Success(customer);
    }

    public CustomerOperationResult Update(int id, CustomerRequest request)
    {
        var validationError = Validate(request);
        if (validationError is not null)
        {
            return CustomerOperationResult.Invalid(validationError);
        }

        if (!_customers.TryGetValue(id, out var existingCustomer))
        {
            return CustomerOperationResult.Missing();
        }

        var updatedCustomer = CreateCustomer(id, request);
        return _customers.TryUpdate(id, updatedCustomer, existingCustomer)
            ? CustomerOperationResult.Success(updatedCustomer)
            : CustomerOperationResult.Missing();
    }

    public bool Delete(int id)
    {
        return _customers.TryRemove(id, out _);
    }

    private static string? Validate(CustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 120)
        {
            return "Name is required and must be 120 characters or fewer.";
        }

        if (string.IsNullOrWhiteSpace(request.Email)
            || request.Email.Length > 254
            || !new EmailAddressAttribute().IsValid(request.Email))
        {
            return "A valid email address is required.";
        }

        if (string.IsNullOrWhiteSpace(request.ShippingAddress) || request.ShippingAddress.Length > 500)
        {
            return "Shipping address is required and must be 500 characters or fewer.";
        }

        return null;
    }

    private static Customer CreateCustomer(int id, CustomerRequest request)
    {
        return new Customer
        {
            Id = id,
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            ShippingAddress = request.ShippingAddress.Trim()
        };
    }
}
