namespace vinyl_store.net.model;

/// <summary>
/// Строка заказа: связывает один заказ с одной пластинкой.
/// Quantity нужен, если клиент берёт несколько экземпляров одной пластинки.
/// UnitPrice, RecordTitle и RecordArtist фиксируют снимок данных на момент заказа.
/// </summary>
public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid RecordId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string RecordTitle { get; set; } = "";
    public string RecordArtist { get; set; } = "";

    public VinylOrder? Order { get; set; }
    public VinylRecord? Record { get; set; }
}
