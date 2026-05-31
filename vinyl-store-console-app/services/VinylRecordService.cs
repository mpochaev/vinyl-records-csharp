using Microsoft.EntityFrameworkCore;
using vinyl_store.net.database;
using vinyl_store.net.dto.request;
using vinyl_store.net.interfaces;
using vinyl_store.net.model;

namespace vinyl_store.net.services;

/// <summary>
/// Сервис каталога: CRUD для виниловых пластинок + простой поиск.
/// </summary>
public class VinylRecordService(StoreDbContext db) : IVinylRecordService
{
    public async Task<IReadOnlyList<VinylRecord>> GetAllAsync(string? search = null, string? genre = null)
    {
        var query = db.VinylRecords.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim().ToLower();
            query = query.Where(x =>
                x.Title.ToLower().Contains(value) ||
                x.Artist.ToLower().Contains(value));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            var value = genre.Trim().ToLower();
            query = query.Where(x => x.Genre.ToLower() == value);
        }

        return await query
            .OrderBy(x => x.Artist)
            .ThenBy(x => x.Title)
            .ToListAsync();
    }

    public async Task<VinylRecord?> GetByIdAsync(Guid id)
        => await db.VinylRecords.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<VinylRecord> AddAsync(CreateVinylRecordRequest request)
    {
        ValidateFields(
            request.Title,
            request.Artist,
            request.Genre,
            request.Pressing,
            request.Condition,
            request.ReleaseYear,
            request.Price,
            request.Stock);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.VinylRecords.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Пластинка с идентификатором {id} уже существует.");
        }

        var record = new VinylRecord
        {
            Id = id,
            Title = request.Title.Trim(),
            Artist = request.Artist.Trim(),
            Genre = request.Genre.Trim(),
            Pressing = request.Pressing.Trim(),
            Condition = request.Condition.Trim(),
            ReleaseYear = request.ReleaseYear,
            Price = request.Price,
            Stock = request.Stock,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.VinylRecords.Add(record);
        await db.SaveChangesAsync();
        return record;
    }

    public async Task<VinylRecord?> UpdateAsync(Guid id, UpdateVinylRecordRequest request)
    {
        ValidateFields(
            request.Title,
            request.Artist,
            request.Genre,
            request.Pressing,
            request.Condition,
            request.ReleaseYear,
            request.Price,
            request.Stock);

        var record = await db.VinylRecords.FirstOrDefaultAsync(x => x.Id == id);
        if (record is null)
        {
            return null;
        }

        record.Title = request.Title.Trim();
        record.Artist = request.Artist.Trim();
        record.Genre = request.Genre.Trim();
        record.Pressing = request.Pressing.Trim();
        record.Condition = request.Condition.Trim();
        record.ReleaseYear = request.ReleaseYear;
        record.Price = request.Price;
        record.Stock = request.Stock;

        await db.SaveChangesAsync();
        return record;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var record = await db.VinylRecords.FirstOrDefaultAsync(x => x.Id == id);
        if (record is null)
        {
            return false;
        }

        var usedInOrders = await db.OrderItems.AnyAsync(x => x.RecordId == id);
        if (usedInOrders)
        {
            throw new InvalidOperationException("Нельзя удалить пластинку: она уже есть в одном или нескольких заказах.");
        }

        db.VinylRecords.Remove(record);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateFields(
        string title,
        string artist,
        string genre,
        string pressing,
        string condition,
        int releaseYear,
        decimal price,
        int stock)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название пластинки не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(artist))
        {
            throw new ArgumentException("Исполнитель не должен быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(genre))
        {
            throw new ArgumentException("Жанр не должен быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(pressing))
        {
            throw new ArgumentException("Тип издания не должен быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(condition))
        {
            throw new ArgumentException("Состояние пластинки не должно быть пустым.");
        }

        if (releaseYear is < 1900 or > 2100)
        {
            throw new ArgumentException("Год релиза должен быть реалистичным.");
        }

        if (price <= 0)
        {
            throw new ArgumentException("Цена должна быть больше нуля.");
        }

        if (stock < 0)
        {
            throw new ArgumentException("Остаток на складе не может быть отрицательным.");
        }
    }
}
