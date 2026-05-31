namespace vinyl_store.net.model;

/// <summary>
/// Статус заказа в магазине виниловых пластинок.
/// Placed — заказ оформлен и пластинки зарезервированы.
/// Purchased — клиент пришёл в магазин, оплатил и забрал пластинки.
/// Cancelled — заказ отменён, пластинки возвращены на склад.
/// </summary>
public enum OrderStatus
{
    Placed,
    Purchased,
    Cancelled
}
