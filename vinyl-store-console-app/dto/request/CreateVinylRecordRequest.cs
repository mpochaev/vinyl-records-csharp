namespace vinyl_store.net.dto.request;

public class CreateVinylRecordRequest
{
    public Guid? Id { get; set; }
    public string Title { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Pressing { get; set; } = "";
    public string Condition { get; set; } = "";
    public int ReleaseYear { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
