using vinyl_store.net.dto.request;
using vinyl_store.net.model;

namespace vinyl_store.net.interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(Guid id);
    Task<Customer> AddAsync(CreateCustomerRequest request);
    Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request);
    Task<bool> DeleteAsync(Guid id);
}
