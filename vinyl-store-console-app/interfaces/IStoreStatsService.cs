using vinyl_store.net.dto.response;

namespace vinyl_store.net.interfaces;

public interface IStoreStatsService
{
    Task<IReadOnlyList<GenreStatsResponse>> GetGenreStatsAsync();
}
