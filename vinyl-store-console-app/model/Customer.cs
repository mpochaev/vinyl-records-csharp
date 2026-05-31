namespace vinyl_store.net.model;

/// <summary>
/// Клиент магазина виниловых пластинок.
/// </summary>
public class Customer
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string FavoriteGenre { get; set; } = "";
    public int BonusPoints { get; set; }

    public List<VinylOrder> Orders { get; set; } = [];
}
