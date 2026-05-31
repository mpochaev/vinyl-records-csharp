namespace vinyl_store.net.dto.response;

public class CustomerLoyaltyResponse
{
    public Guid CustomerId { get; set; }
    public string FullName { get; set; } = "";
    public int BonusPoints { get; set; }
}
