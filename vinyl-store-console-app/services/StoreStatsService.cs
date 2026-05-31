using Microsoft.EntityFrameworkCore;
using vinyl_store.net.database;
using vinyl_store.net.dto.response;
using vinyl_store.net.interfaces;

namespace vinyl_store.net.services;

/// <summary>
/// Небольшая аналитика магазина: группировка каталога по жанрам.
/// </summary>
public class StoreStatsService(StoreDbContext db) : IStoreStatsService
{
    public async Task<IReadOnlyList<GenreStatsResponse>> GetGenreStatsAsync()
        => await db.VinylRecords
            .AsNoTracking()
            .GroupBy(x => x.Genre)
            .Select(g => new GenreStatsResponse
            {
                Genre = g.Key,
                RecordCount = g.Count(),
                TotalStock = g.Sum(x => x.Stock),
                TotalStockValue = g.Sum(x => x.Stock * x.Price)
            })
            .OrderByDescending(x => x.TotalStockValue)
            .ToListAsync();
}
