namespace vinyl_store.net.dto.request;

public class UpdateCustomerRequest
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string FavoriteGenre { get; set; } = "";
}
