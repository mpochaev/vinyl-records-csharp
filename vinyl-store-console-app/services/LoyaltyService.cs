using vinyl_store.net.interfaces;
using vinyl_store.net.model;

namespace vinyl_store.net.services;

/// <summary>
/// Простая программа лояльности: 1 бонус за каждые 100 рублей покупки.
/// </summary>
public class LoyaltyService : ILoyaltyService
{
    public int CalculateEarnedPoints(decimal orderTotal)
        => (int)Math.Floor(orderTotal / 100m);

    public void AddPoints(Customer customer, int points)
    {
        if (points > 0)
        {
            customer.BonusPoints += points;
        }
    }

    public void RemovePoints(Customer customer, int points)
    {
        if (points > 0)
        {
            customer.BonusPoints = Math.Max(0, customer.BonusPoints - points);
        }
    }
}
