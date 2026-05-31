namespace vinyl_store.net.dto.response;

public class OrderItemResponse
{
    public Guid RecordId { get; set; }
    public string RecordTitle { get; set; } = "";
    public string RecordArtist { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
