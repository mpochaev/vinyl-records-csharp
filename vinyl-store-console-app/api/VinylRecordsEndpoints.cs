using vinyl_store.net.dto;
using vinyl_store.net.dto.request;
using vinyl_store.net.dto.response;
using vinyl_store.net.interfaces;

namespace vinyl_store.net.api;

public static class VinylRecordsEndpoints
{
    /// <summary>
    /// Группа endpoint-ов для работы с каталогом виниловых пластинок.
    /// </summary>
    public static RouteGroupBuilder MapVinylRecordsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/records").WithTags("Vinyl Records");

        group.MapGet("/", async (string? search, string? genre, IVinylRecordService records, IMapper mapper) =>
            {
                var result = await records.GetAllAsync(search, genre);
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список пластинок")
            .WithDescription("Возвращает каталог. Можно передать query-параметры search и genre для фильтрации.")
            .Produces<IEnumerable<VinylRecordResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{recordId:guid}", async (Guid recordId, IVinylRecordService records, IMapper mapper) =>
            {
                var record = await records.GetByIdAsync(recordId);
                return record is null
                    ? Results.NotFound(new ErrorResponse { Message = "Пластинка не найдена." })
                    : Results.Ok(mapper.Map(record));
            })
            .WithSummary("Получить пластинку по идентификатору")
            .Produces<VinylRecordResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateVinylRecordRequest body, IVinylRecordService records, IMapper mapper) =>
            {
                try
                {
                    var created = await records.AddAsync(body);
                    return Results.Created($"/api/records/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить пластинку")
            .Produces<VinylRecordResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{recordId:guid}", async (Guid recordId, UpdateVinylRecordRequest body, IVinylRecordService records, IMapper mapper) =>
            {
                try
                {
                    var updated = await records.UpdateAsync(recordId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Пластинка не найдена." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить пластинку")
            .Produces<VinylRecordResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{recordId:guid}", async (Guid recordId, IVinylRecordService records) =>
            {
                try
                {
                    var deleted = await records.DeleteAsync(recordId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Пластинка не найдена." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить пластинку")
            .WithDescription("Удаление запрещено, если пластинка уже была в заказе.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
