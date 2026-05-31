using vinyl_store.net.model;

namespace vinyl_store.net.interfaces;

public interface ILoyaltyService
{
    int CalculateEarnedPoints(decimal orderTotal);
    void AddPoints(Customer customer, int points);
    void RemovePoints(Customer customer, int points);
}
