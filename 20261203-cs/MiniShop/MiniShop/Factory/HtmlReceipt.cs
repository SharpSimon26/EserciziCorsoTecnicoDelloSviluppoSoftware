using MiniShop.Models;

namespace MiniShop.Factory;

public sealed class HtmlReceipt : IReceipt
{
    // Per la demo: HTML mostrato come testo, non destinato a un browser.
    public string Render(Order order, decimal total) =>
        $"<p>Ordine <strong>{order.Id}</strong> - Totale: {total:0.00} EUR</p>";
}
