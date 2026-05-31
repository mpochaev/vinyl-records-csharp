namespace vinyl_store.net.dto.response;

public class GenreStatsResponse
{
    public string Genre { get; set; } = "";
    public int RecordCount { get; set; }
    public int TotalStock { get; set; }
    public decimal TotalStockValue { get; set; }
}
