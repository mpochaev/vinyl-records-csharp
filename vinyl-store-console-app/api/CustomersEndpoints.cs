using vinyl_store.net.dto;
using vinyl_store.net.dto.request;
using vinyl_store.net.dto.response;
using vinyl_store.net.interfaces;

namespace vinyl_store.net.api;

public static class CustomersEndpoints
{
    /// <summary>
    /// Группа endpoint-ов для клиентов и бонусной программы.
    /// </summary>
    public static RouteGroupBuilder MapCustomersEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/customers").WithTags("Customers");

        group.MapGet("/", async (ICustomerService customers, IMapper mapper) =>
            {
                var result = await customers.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список клиентов")
            .Produces<IEnumerable<CustomerResponse>>(StatusCodes.Status200OK);


        group.MapGet("/{customerId:guid}/orders", async (Guid customerId, ICustomerService customers, IOrderService orders, IMapper mapper) =>
            {
                var customer = await customers.GetByIdAsync(customerId);
                if (customer is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Клиент не найден." });
                }

                var result = await orders.GetByCustomerIdAsync(customerId);
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить историю заказов клиента")
            .WithDescription("Специальный endpoint для предметной области: показывает, какие пластинки заказывал конкретный клиент.")
            .Produces<IEnumerable<OrderResponse>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{customerId:guid}/loyalty", async (Guid customerId, ICustomerService customers, IMapper mapper) =>
            {
                var customer = await customers.GetByIdAsync(customerId);
                return customer is null
                    ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                    : Results.Ok(mapper.MapLoyalty(customer));
            })
            .WithSummary("Получить бонусный баланс клиента")
            .Produces<CustomerLoyaltyResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{customerId:guid}", async (Guid customerId, ICustomerService customers, IMapper mapper) =>
            {
                var customer = await customers.GetByIdAsync(customerId);
                return customer is null
                    ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                    : Results.Ok(mapper.Map(customer));
            })
            .WithSummary("Получить клиента по идентификатору")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateCustomerRequest body, ICustomerService customers, IMapper mapper) =>
            {
                try
                {
                    var created = await customers.AddAsync(body);
                    return Results.Created($"/api/customers/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить клиента")
            .Produces<CustomerResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{customerId:guid}", async (Guid customerId, UpdateCustomerRequest body, ICustomerService customers, IMapper mapper) =>
            {
                try
                {
                    var updated = await customers.UpdateAsync(customerId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить клиента")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{customerId:guid}", async (Guid customerId, ICustomerService customers) =>
            {
                try
                {
                    var deleted = await customers.DeleteAsync(customerId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Клиент не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить клиента")
            .WithDescription("Удаление запрещено, если у клиента уже есть заказы.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
