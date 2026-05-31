using vinyl_store.net.model;

namespace vinyl_store.net.interfaces;

public interface IReceiptService
{
    Task<ReceiptFile> BuildReceiptAsync(VinylOrder order);
}
