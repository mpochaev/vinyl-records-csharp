using vinyl_store.net.dto.response;
using vinyl_store.net.model;

namespace vinyl_store.net.dto;

public interface IMapper
{
    VinylRecordResponse Map(VinylRecord record);
    CustomerResponse Map(Customer customer);
    CustomerLoyaltyResponse MapLoyalty(Customer customer);
    OrderResponse Map(VinylOrder order);
}
