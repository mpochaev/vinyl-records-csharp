using vinyl_store.net.dto.response;
using vinyl_store.net.interfaces;

namespace vinyl_store.net.api;

public static class StatsEndpoints
{
    /// <summary>
    /// Небольшая аналитика по магазину.
    /// </summary>
    public static RouteGroupBuilder MapStatsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/stats").WithTags("Stats");

        group.MapGet("/genres", async (IStoreStatsService stats) =>
            {
                var result = await stats.GetGenreStatsAsync();
                return Results.Ok(result);
            })
            .WithSummary("Статистика каталога по жанрам")
            .WithDescription("Показывает количество релизов, общий остаток и стоимость склада по каждому жанру.")
            .Produces<IEnumerable<GenreStatsResponse>>(StatusCodes.Status200OK);

        return api;
    }
}
