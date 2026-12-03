namespace MiniShop.Factory;

public sealed class TextReceiptCreator : ReceiptCreator
{
    protected override IReceipt CreateReceipt() => new TextReceipt();
}
