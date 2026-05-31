namespace vinyl_store.net.model;

/// <summary>
/// Заказ клиента. Состав заказа хранится отдельно в таблице order_items.
/// </summary>
public class VinylOrder
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
    public decimal Total { get; set; }
    public int EarnedPoints { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public string Comment { get; set; } = "";

    public Customer? Customer { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}
