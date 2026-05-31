using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using vinyl_store.net.api;
using vinyl_store.net.database;
using vinyl_store.net.dto;
using vinyl_store.net.interfaces;
using vinyl_store.net.services;

// Vinyl Store API — backend магазина виниловых пластинок.
// Стек: ASP.NET Core Minimal API, EF Core, PostgreSQL, Swagger.
// Здесь собирается приложение: JSON, Swagger, подключение к базе,
// регистрация сервисов и групп endpoint-ов. Бизнес-логика вынесена в services.
var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// JSON
// -----------------------------------------------------------------------------
// Enum-значения, такие как OrderStatus, отдаются в Swagger и ответах как строки.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// -----------------------------------------------------------------------------
// SWAGGER / OPENAPI
// -----------------------------------------------------------------------------
// Swagger нужен, чтобы открыть страницу /swagger и проверять API прямо в браузере.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Vinyl Store API",
        Version = "v1",
        Description = "API магазина виниловых пластинок: каталог, клиенты, заказы, бонусы и чек."
    });
});

// -----------------------------------------------------------------------------
// DATABASE (EF Core + PostgreSQL)
// -----------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Не найдена строка подключения ConnectionStrings:Postgres.");

builder.Services.AddDbContext<StoreDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// -----------------------------------------------------------------------------
// SERVICES (бизнес-логика)
// -----------------------------------------------------------------------------
builder.Services.AddScoped<IVinylRecordService, VinylRecordService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ILoyaltyService, LoyaltyService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IReceiptService, ReceiptService>();
builder.Services.AddScoped<IStoreStatsService, StoreStatsService>();
builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
        await db.Database.EnsureCreatedAsync();
        await DbSeed.SeedAsync(db);
    }

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Vinyl Store API v1");
        options.RoutePrefix = "swagger";
    });
}

var api = app.MapGroup("/api");
api.MapVinylRecordsEndpoints();
api.MapCustomersEndpoints();
api.MapOrdersEndpoints();
api.MapStatsEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "Vinyl Store API работает. Откройте /swagger или /api/records, /api/customers, /api/orders, /api/stats/genres."
}));

await app.RunAsync();
