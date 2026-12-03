using MiniShop.Models;

namespace MiniShop.Factory;

public abstract class ReceiptCreator
{
    public string IssueReceipt(Order order, decimal total) =>
        CreateReceipt().Render(order, total);

    protected abstract IReceipt CreateReceipt();
}
