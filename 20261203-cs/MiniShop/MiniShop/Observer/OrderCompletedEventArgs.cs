using MiniShop.Models;

namespace MiniShop.Observer;

public sealed class OrderCompletedEventArgs : EventArgs
{
    public Order Order { get; }
    public decimal Total { get; }

    public OrderCompletedEventArgs(Order order, decimal total)
    {
        Order = order;
        Total = total;
    }
}
