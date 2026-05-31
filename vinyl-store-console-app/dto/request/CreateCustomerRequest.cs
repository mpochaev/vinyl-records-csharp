namespace vinyl_store.net.dto.request;

public class CreateCustomerRequest
{
    public Guid? Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string FavoriteGenre { get; set; } = "";
}
