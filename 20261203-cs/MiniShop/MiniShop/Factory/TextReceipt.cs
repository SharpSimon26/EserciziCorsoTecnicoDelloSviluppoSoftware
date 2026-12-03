using MiniShop.Models;

namespace MiniShop.Factory;

public sealed class TextReceipt : IReceipt
{
    public string Render(Order order, decimal total) =>
        $"RICEVUTA TESTO | Ordine {order.Id} | Totale: {total:0.00} EUR";
}
