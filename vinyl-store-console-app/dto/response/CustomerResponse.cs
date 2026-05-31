namespace vinyl_store.net.dto.response;

public class CustomerResponse
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string FavoriteGenre { get; set; } = "";
    public int BonusPoints { get; set; }
}
