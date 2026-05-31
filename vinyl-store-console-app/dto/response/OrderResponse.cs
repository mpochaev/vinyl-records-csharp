namespace vinyl_store.net.dto.response;

public class OrderResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
    public decimal Total { get; set; }
    public List<Guid> RecordIds { get; set; } = [];
    public int RecordCount { get; set; }
    public int EarnedPoints { get; set; }
    public string Status { get; set; } = "";
    public string Comment { get; set; } = "";
    public List<OrderItemResponse> Items { get; set; } = [];
}
