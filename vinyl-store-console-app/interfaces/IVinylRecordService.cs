using vinyl_store.net.dto.request;
using vinyl_store.net.model;

namespace vinyl_store.net.interfaces;

public interface IVinylRecordService
{
    Task<IReadOnlyList<VinylRecord>> GetAllAsync(string? search = null, string? genre = null);
    Task<VinylRecord?> GetByIdAsync(Guid id);
    Task<VinylRecord> AddAsync(CreateVinylRecordRequest request);
    Task<VinylRecord?> UpdateAsync(Guid id, UpdateVinylRecordRequest request);
    Task<bool> DeleteAsync(Guid id);
}
