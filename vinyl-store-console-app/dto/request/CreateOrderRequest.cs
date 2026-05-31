namespace vinyl_store.net.dto.request;

public class CreateOrderRequest
{
    public Guid CustomerId { get; set; }
    public List<Guid> RecordIds { get; set; } = [];
    public string Comment { get; set; } = "";
}
