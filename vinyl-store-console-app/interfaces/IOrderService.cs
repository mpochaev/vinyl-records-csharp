using vinyl_store.net.dto.request;
using vinyl_store.net.model;

namespace vinyl_store.net.interfaces;

public interface IOrderService
{
    Task<IReadOnlyList<VinylOrder>> GetAllAsync();
    Task<IReadOnlyList<VinylOrder>> GetByCustomerIdAsync(Guid customerId);
    Task<VinylOrder?> GetByIdAsync(Guid id);
    Task<VinylOrder> CreateAsync(CreateOrderRequest request);
    Task<VinylOrder?> UpdateAsync(Guid id, CreateOrderRequest request);
    Task<VinylOrder?> MarkAsPurchasedAsync(Guid id);
    Task<VinylOrder?> CancelAsync(Guid id);
    Task<bool> DeleteAsync(Guid id);
}
