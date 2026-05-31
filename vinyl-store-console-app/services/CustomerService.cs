using Microsoft.EntityFrameworkCore;
using vinyl_store.net.database;
using vinyl_store.net.dto.request;
using vinyl_store.net.interfaces;
using vinyl_store.net.model;

namespace vinyl_store.net.services;

/// <summary>
/// Сервис клиентов: CRUD и проверка уникальности email.
/// </summary>
public class CustomerService(StoreDbContext db) : ICustomerService
{
    public async Task<IReadOnlyList<Customer>> GetAllAsync()
        => await db.Customers
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .ToListAsync();

    public async Task<Customer?> GetByIdAsync(Guid id)
        => await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Customer> AddAsync(CreateCustomerRequest request)
    {
        ValidateFields(request.FullName, request.Email, request.FavoriteGenre);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Customers.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Клиент с идентификатором {id} уже существует.");
        }

        var email = request.Email.Trim().ToLower();
        if (await db.Customers.AnyAsync(x => x.Email == email))
        {
            throw new InvalidOperationException("Клиент с таким email уже существует.");
        }

        var customer = new Customer
        {
            Id = id,
            FullName = request.FullName.Trim(),
            Email = email,
            FavoriteGenre = request.FavoriteGenre.Trim(),
            BonusPoints = 0
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request)
    {
        ValidateFields(request.FullName, request.Email, request.FavoriteGenre);

        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (customer is null)
        {
            return null;
        }

        var email = request.Email.Trim().ToLower();
        var emailUsed = await db.Customers.AnyAsync(x => x.Id != id && x.Email == email);
        if (emailUsed)
        {
            throw new InvalidOperationException("Клиент с таким email уже существует.");
        }

        customer.FullName = request.FullName.Trim();
        customer.Email = email;
        customer.FavoriteGenre = request.FavoriteGenre.Trim();

        await db.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (customer is null)
        {
            return false;
        }

        var hasOrders = await db.Orders.AnyAsync(x => x.CustomerId == id);
        if (hasOrders)
        {
            throw new InvalidOperationException("Нельзя удалить клиента: у него уже есть заказы.");
        }

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateFields(string fullName, string email, string favoriteGenre)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Имя клиента не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Email должен быть заполнен и содержать символ @.");
        }

        if (string.IsNullOrWhiteSpace(favoriteGenre))
        {
            throw new ArgumentException("Любимый жанр не должен быть пустым.");
        }
    }
}
