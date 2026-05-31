using System.Text;
using Microsoft.EntityFrameworkCore;
using vinyl_store.net.database;
using vinyl_store.net.interfaces;
using vinyl_store.net.model;

namespace vinyl_store.net.services;

/// <summary>
/// Сервис формирования текстового чека по заказу.
/// </summary>
public class ReceiptService(StoreDbContext db) : IReceiptService
{
    public async Task<ReceiptFile> BuildReceiptAsync(VinylOrder order)
    {
        var items = order.Items.Count > 0
            ? order.Items
            : await db.OrderItems
                .AsNoTracking()
                .Where(x => x.OrderId == order.Id)
                .OrderBy(x => x.RecordArtist)
                .ThenBy(x => x.RecordTitle)
                .ToListAsync();

        var builder = new StringBuilder();
        builder.AppendLine("VINYL STORE");
        builder.AppendLine("Кассовый чек");
        builder.AppendLine(new string('-', 44));
        builder.AppendLine($"Заказ: {order.Id}");
        builder.AppendLine($"Дата (UTC): {order.CreatedAtUtc:yyyy-MM-dd HH:mm:ss}");
        builder.AppendLine($"Статус: {order.Status}");
        builder.AppendLine($"Клиент: {order.CustomerName} ({order.CustomerId})");
        builder.AppendLine(new string('-', 44));
        builder.AppendLine("Пластинки:");

        foreach (var item in items)
        {
            builder.AppendLine(
                $"- {item.RecordArtist} — {item.RecordTitle} x{item.Quantity} = {item.UnitPrice * item.Quantity:F2} RUB");
        }

        builder.AppendLine(new string('-', 44));
        builder.AppendLine($"ИТОГО: {order.Total:F2} RUB");
        builder.AppendLine($"Начислено бонусов: {order.EarnedPoints}");
        if (!string.IsNullOrWhiteSpace(order.Comment))
        {
            builder.AppendLine($"Комментарий: {order.Comment}");
        }
        builder.AppendLine("Спасибо за покупку и бережное отношение к винилу!");

        return new ReceiptFile
        {
            FileName = $"vinyl-receipt-{order.Id}.txt",
            ContentType = "text/plain; charset=utf-8",
            Content = Encoding.UTF8.GetBytes(builder.ToString())
        };
    }
}
