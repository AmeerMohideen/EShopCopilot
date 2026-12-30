using EShop.ApiService.Models;

namespace EShop.ApiService.Services;

public interface ICustomerService
{
    IReadOnlyCollection<Customer> GetAll();
    Customer? GetById(int id);
    CustomerOperationResult Create(CustomerRequest request);
    CustomerOperationResult Update(int id, CustomerRequest request);
    bool Delete(int id);
}
