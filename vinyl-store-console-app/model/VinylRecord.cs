namespace vinyl_store.net.model;

/// <summary>
/// Пластинка в каталоге магазина.
/// Оставлены только поля, которые реально нужны для каталога магазина:
/// релиз, исполнитель, жанр, тип издания, состояние, год выхода, цена и остаток.
/// </summary>
public class VinylRecord
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Pressing { get; set; } = "";
    public string Condition { get; set; } = "";
    public int ReleaseYear { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public List<OrderItem> OrderItems { get; set; } = [];
}
