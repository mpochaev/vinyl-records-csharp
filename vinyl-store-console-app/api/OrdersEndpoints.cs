using vinyl_store.net.dto;
using vinyl_store.net.dto.request;
using vinyl_store.net.dto.response;
using vinyl_store.net.interfaces;

namespace vinyl_store.net.api;

public static class OrdersEndpoints
{
    /// <summary>
    /// Группа endpoint-ов для заказов, списания остатков, бонусов, статусов и чеков.
    /// </summary>
    public static RouteGroupBuilder MapOrdersEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/orders").WithTags("Orders");

        group.MapGet("/", async (IOrderService orders, IMapper mapper) =>
            {
                var result = await orders.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список заказов")
            .WithDescription("Возвращает историю заказов: клиент, список id пластинок, сумма, статус и начисленные бонусы.")
            .Produces<IEnumerable<OrderResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{orderId:guid}", async (Guid orderId, IOrderService orders, IMapper mapper) =>
            {
                var order = await orders.GetByIdAsync(orderId);
                return order is null
                    ? Results.NotFound(new ErrorResponse { Message = "Заказ не найден." })
                    : Results.Ok(mapper.Map(order));
            })
            .WithSummary("Получить заказ по идентификатору")
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateOrderRequest body, IOrderService orders, IMapper mapper) =>
            {
                try
                {
                    var created = await orders.CreateAsync(body);
                    return Results.Created($"/api/orders/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать заказ")
            .WithDescription("Списывает пластинки со склада, начисляет клиенту бонусы и ставит статус Placed.")
            .Produces<OrderResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{orderId:guid}", async (Guid orderId, CreateOrderRequest body, IOrderService orders, IMapper mapper) =>
            {
                try
                {
                    var updated = await orders.UpdateAsync(orderId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Заказ не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить заказ")
            .WithDescription("Можно изменять только заказ со статусом Placed: старые пластинки возвращаются, новые списываются, бонусы пересчитываются.")
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{orderId:guid}/purchase", async (Guid orderId, IOrderService orders, IMapper mapper) =>
            {
                try
                {
                    var updated = await orders.MarkAsPurchasedAsync(orderId);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Заказ не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Подтвердить выкуп заказа")
            .WithDescription("Меняет статус заказа на Purchased, когда клиент оплатил и забрал пластинки в магазине.")
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{orderId:guid}/cancel", async (Guid orderId, IOrderService orders, IMapper mapper) =>
            {
                try
                {
                    var updated = await orders.CancelAsync(orderId);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Заказ не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Отменить заказ")
            .WithDescription("Возвращает зарезервированные пластинки на склад, откатывает бонусы и ставит статус Cancelled.")
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{orderId:guid}", async (Guid orderId, IOrderService orders) =>
            {
                var deleted = await orders.DeleteAsync(orderId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Заказ не найден." });
            })
            .WithSummary("Удалить заказ")
            .WithDescription("Если заказ ещё Placed, удаление возвращает пластинки на склад и откатывает бонусы.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{orderId:guid}/receipt", async (Guid orderId, IOrderService orders, IReceiptService receipts) =>
            {
                var order = await orders.GetByIdAsync(orderId);
                if (order is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Заказ не найден." });
                }

                var receipt = await receipts.BuildReceiptAsync(order);
                return Results.File(receipt.Content, receipt.ContentType, receipt.FileName);
            })
            .WithSummary("Скачать текстовый чек")
            .WithDescription("Формирует простой TXT-чек с названиями пластинок, статусом заказа, итогом и бонусами.")
            .Produces(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
