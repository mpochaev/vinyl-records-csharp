using Microsoft.EntityFrameworkCore;
using vinyl_store.net.database;
using vinyl_store.net.dto.request;
using vinyl_store.net.interfaces;
using vinyl_store.net.model;

namespace vinyl_store.net.services;

/// <summary>
/// Сервис заказов: создание, изменение, подтверждение, отмена, удаление,
/// пересчёт остатков и бонусов.
/// </summary>
public class OrderService(StoreDbContext db, ILoyaltyService loyaltyService) : IOrderService
{
    public async Task<IReadOnlyList<VinylOrder>> GetAllAsync()
        => await QueryOrders()
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

    public async Task<IReadOnlyList<VinylOrder>> GetByCustomerIdAsync(Guid customerId)
        => await QueryOrders()
            .AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

    public async Task<VinylOrder?> GetByIdAsync(Guid id)
        => await QueryOrders()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<VinylOrder> CreateAsync(CreateOrderRequest request)
    {
        ValidateOrderRequest(request);

        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == request.CustomerId);
        if (customer is null)
        {
            throw new InvalidOperationException("Клиент не найден.");
        }

        var items = await BuildItemsAndReserveStockAsync(request.RecordIds);
        var total = CalculateTotal(items);
        var earnedPoints = loyaltyService.CalculateEarnedPoints(total);
        loyaltyService.AddPoints(customer, earnedPoints);

        var order = new VinylOrder
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            CustomerName = customer.FullName,
            CreatedAtUtc = DateTime.UtcNow,
            Total = total,
            EarnedPoints = earnedPoints,
            Status = OrderStatus.Placed,
            Comment = request.Comment.Trim(),
            Items = items
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return await GetTrackedOrderAsync(order.Id) ?? order;
    }

    public async Task<VinylOrder?> UpdateAsync(Guid id, CreateOrderRequest request)
    {
        ValidateOrderRequest(request);

        var order = await GetTrackedOrderAsync(id);
        if (order is null)
        {
            return null;
        }

        if (order.Status != OrderStatus.Placed)
        {
            throw new InvalidOperationException("Можно изменять только оформленный заказ со статусом Placed.");
        }

        var oldCustomer = await db.Customers.FirstAsync(x => x.Id == order.CustomerId);
        loyaltyService.RemovePoints(oldCustomer, order.EarnedPoints);
        var oldItems = order.Items.ToList();
        await RestoreStockAsync(oldItems);
        db.OrderItems.RemoveRange(oldItems);
        order.Items.Clear();

        var newCustomer = await db.Customers.FirstOrDefaultAsync(x => x.Id == request.CustomerId);
        if (newCustomer is null)
        {
            throw new InvalidOperationException("Клиент не найден.");
        }

        var newItems = await BuildItemsAndReserveStockAsync(request.RecordIds);
        var total = CalculateTotal(newItems);
        var earnedPoints = loyaltyService.CalculateEarnedPoints(total);
        loyaltyService.AddPoints(newCustomer, earnedPoints);

        order.CustomerId = newCustomer.Id;
        order.CustomerName = newCustomer.FullName;
        order.Total = total;
        order.EarnedPoints = earnedPoints;
        order.Status = OrderStatus.Placed;
        order.Comment = request.Comment.Trim();
        foreach (var item in newItems)
        {
            order.Items.Add(item);
        }

        await db.SaveChangesAsync();
        return await GetTrackedOrderAsync(order.Id);
    }

    public async Task<VinylOrder?> MarkAsPurchasedAsync(Guid id)
    {
        var order = await GetTrackedOrderAsync(id);
        if (order is null)
        {
            return null;
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Нельзя подтвердить оплату отменённого заказа.");
        }

        order.Status = OrderStatus.Purchased;
        await db.SaveChangesAsync();
        return order;
    }

    public async Task<VinylOrder?> CancelAsync(Guid id)
    {
        var order = await GetTrackedOrderAsync(id);
        if (order is null)
        {
            return null;
        }

        if (order.Status == OrderStatus.Purchased)
        {
            throw new InvalidOperationException("Нельзя отменить уже выкупленный заказ.");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            return order;
        }

        await RollbackPlacedOrderAsync(order);
        order.Status = OrderStatus.Cancelled;

        await db.SaveChangesAsync();
        return order;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var order = await GetTrackedOrderAsync(id);
        if (order is null)
        {
            return false;
        }

        // Если заказ ещё только оформлен, удаление работает как полная отмена:
        // возвращаем пластинки на склад и откатываем начисленные бонусы.
        // Для Purchased/Cancelled удаляется только запись истории вместе со строками заказа.
        if (order.Status == OrderStatus.Placed)
        {
            await RollbackPlacedOrderAsync(order);
        }

        db.Orders.Remove(order);
        await db.SaveChangesAsync();
        return true;
    }

    private IQueryable<VinylOrder> QueryOrders()
        => db.Orders.Include(x => x.Items);

    private async Task<VinylOrder?> GetTrackedOrderAsync(Guid id)
        => await db.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

    private async Task RollbackPlacedOrderAsync(VinylOrder order)
    {
        var customer = await db.Customers.FirstAsync(x => x.Id == order.CustomerId);
        loyaltyService.RemovePoints(customer, order.EarnedPoints);
        await RestoreStockAsync(order.Items);
    }

    private static void ValidateOrderRequest(CreateOrderRequest request)
    {
        if (request.CustomerId == Guid.Empty)
        {
            throw new ArgumentException("Не указан клиент.");
        }

        if (request.RecordIds.Count == 0)
        {
            throw new ArgumentException("В заказе должна быть хотя бы одна пластинка.");
        }

        if (request.RecordIds.Any(x => x == Guid.Empty))
        {
            throw new ArgumentException("В списке пластинок есть пустой Guid.");
        }
    }

    private async Task<List<OrderItem>> BuildItemsAndReserveStockAsync(IReadOnlyList<Guid> recordIds)
    {
        var groupedIds = recordIds
            .GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count());

        var records = await db.VinylRecords
            .Where(x => groupedIds.Keys.Contains(x.Id))
            .ToListAsync();

        foreach (var pair in groupedIds)
        {
            var record = records.FirstOrDefault(x => x.Id == pair.Key);
            if (record is null)
            {
                throw new InvalidOperationException($"Пластинка {pair.Key} не найдена.");
            }

            if (record.Stock < pair.Value)
            {
                throw new InvalidOperationException(
                    $"Недостаточный остаток для пластинки \"{record.Artist} — {record.Title}\". Осталось: {record.Stock}.");
            }
        }

        var items = new List<OrderItem>();
        foreach (var pair in groupedIds)
        {
            var record = records.First(x => x.Id == pair.Key);
            record.Stock -= pair.Value;

            items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                RecordId = record.Id,
                Quantity = pair.Value,
                UnitPrice = record.Price,
                RecordTitle = record.Title,
                RecordArtist = record.Artist
            });
        }

        return items;
    }

    private async Task RestoreStockAsync(IEnumerable<OrderItem> items)
    {
        var itemList = items.ToList();
        if (itemList.Count == 0)
        {
            return;
        }

        var recordIds = itemList.Select(x => x.RecordId).Distinct().ToList();
        var records = await db.VinylRecords
            .Where(x => recordIds.Contains(x.Id))
            .ToListAsync();

        foreach (var item in itemList)
        {
            var record = records.FirstOrDefault(x => x.Id == item.RecordId);
            if (record is not null)
            {
                record.Stock += item.Quantity;
            }
        }
    }

    private static decimal CalculateTotal(IEnumerable<OrderItem> items)
        => items.Sum(x => x.UnitPrice * x.Quantity);
}
