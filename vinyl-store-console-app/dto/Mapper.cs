using vinyl_store.net.dto.response;
using vinyl_store.net.model;

namespace vinyl_store.net.dto;

/// <summary>
/// Простой маппер: превращает внутренние сущности в DTO-ответы API.
/// </summary>
public class Mapper : IMapper
{
    public VinylRecordResponse Map(VinylRecord record) => new()
    {
        Id = record.Id,
        Title = record.Title,
        Artist = record.Artist,
        Genre = record.Genre,
        Pressing = record.Pressing,
        Condition = record.Condition,
        ReleaseYear = record.ReleaseYear,
        Price = record.Price,
        Stock = record.Stock
    };

    public CustomerResponse Map(Customer customer) => new()
    {
        Id = customer.Id,
        FullName = customer.FullName,
        Email = customer.Email,
        FavoriteGenre = customer.FavoriteGenre,
        BonusPoints = customer.BonusPoints
    };

    public CustomerLoyaltyResponse MapLoyalty(Customer customer) => new()
    {
        CustomerId = customer.Id,
        FullName = customer.FullName,
        BonusPoints = customer.BonusPoints
    };

    public OrderResponse Map(VinylOrder order)
    {
        var items = order.Items
            .OrderBy(x => x.RecordArtist)
            .ThenBy(x => x.RecordTitle)
            .Select(x => new OrderItemResponse
            {
                RecordId = x.RecordId,
                RecordTitle = x.RecordTitle,
                RecordArtist = x.RecordArtist,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                LineTotal = x.UnitPrice * x.Quantity
            })
            .ToList();

        return new OrderResponse
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            CustomerName = order.CustomerName,
            CreatedAtUtc = order.CreatedAtUtc,
            Total = order.Total,
            RecordIds = order.Items
                .SelectMany(x => Enumerable.Repeat(x.RecordId, x.Quantity))
                .ToList(),
            RecordCount = order.Items.Sum(x => x.Quantity),
            EarnedPoints = order.EarnedPoints,
            Status = order.Status.ToString(),
            Comment = order.Comment,
            Items = items
        };
    }
}
