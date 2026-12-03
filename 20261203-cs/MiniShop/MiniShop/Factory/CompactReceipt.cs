using MiniShop.Models;

namespace MiniShop.Factory;

public sealed class CompactReceipt : IReceipt
{
    public string Render(Order order, decimal total) =>
        $"Ordine {order.Id}: {total:0.00} EUR";
}
