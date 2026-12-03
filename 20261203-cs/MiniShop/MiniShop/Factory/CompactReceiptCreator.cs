namespace MiniShop.Factory;

public sealed class CompactReceiptCreator : ReceiptCreator
{
    protected override IReceipt CreateReceipt() => new CompactReceipt();
}
