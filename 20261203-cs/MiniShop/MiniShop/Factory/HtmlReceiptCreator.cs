namespace MiniShop.Factory;

public sealed class HtmlReceiptCreator : ReceiptCreator
{
    protected override IReceipt CreateReceipt() => new HtmlReceipt();
}
