using Microsoft.EntityFrameworkCore;
using vinyl_store.net.model;

namespace vinyl_store.net.database;

/// <summary>
/// Небольшое стартовое наполнение, чтобы Swagger было удобно проверять сразу после запуска.
/// </summary>
public static class DbSeed
{
    public static readonly Guid DarkSideId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
    public static readonly Guid AbbeyRoadId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
    public static readonly Guid KindOfBlueId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3");
    public static readonly Guid ThrillerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa4");
    public static readonly Guid CustomerNinaId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
    public static readonly Guid CustomerMaksimId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2");

    public static async Task SeedAsync(StoreDbContext db)
    {
        if (await db.VinylRecords.AnyAsync() || await db.Customers.AnyAsync())
        {
            return;
        }

        db.VinylRecords.AddRange(
            new VinylRecord
            {
                Id = DarkSideId,
                Title = "The Dark Side of the Moon",
                Artist = "Pink Floyd",
                Genre = "Rock",
                Pressing = "Reissue 180g",
                Condition = "Near Mint",
                ReleaseYear = 1973,
                Price = 4200m,
                Stock = 4,
                CreatedAtUtc = DateTime.UtcNow
            },
            new VinylRecord
            {
                Id = AbbeyRoadId,
                Title = "Abbey Road",
                Artist = "The Beatles",
                Genre = "Rock",
                Pressing = "Anniversary Edition",
                Condition = "Mint",
                ReleaseYear = 1969,
                Price = 3900m,
                Stock = 6,
                CreatedAtUtc = DateTime.UtcNow
            },
            new VinylRecord
            {
                Id = KindOfBlueId,
                Title = "Kind of Blue",
                Artist = "Miles Davis",
                Genre = "Jazz",
                Pressing = "Blue Vinyl Limited",
                Condition = "Mint",
                ReleaseYear = 1959,
                Price = 5200m,
                Stock = 2,
                CreatedAtUtc = DateTime.UtcNow
            },
            new VinylRecord
            {
                Id = ThrillerId,
                Title = "Thriller",
                Artist = "Michael Jackson",
                Genre = "Pop",
                Pressing = "Classic LP",
                Condition = "Very Good Plus",
                ReleaseYear = 1982,
                Price = 4500m,
                Stock = 5,
                CreatedAtUtc = DateTime.UtcNow
            });

        db.Customers.AddRange(
            new Customer
            {
                Id = CustomerNinaId,
                FullName = "Нина Романова",
                Email = "nina.vinyl@mail.ru",
                FavoriteGenre = "Jazz",
                BonusPoints = 0
            },
            new Customer
            {
                Id = CustomerMaksimId,
                FullName = "Максим Орлов",
                Email = "max.rock@mail.ru",
                FavoriteGenre = "Rock",
                BonusPoints = 0
            });

        await db.SaveChangesAsync();
    }
}
