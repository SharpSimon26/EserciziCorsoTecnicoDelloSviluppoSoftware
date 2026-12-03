namespace MiniShop.Shipping;

public sealed class ExpressShipping : IShippingStrategy
{
    public decimal Calculate(decimal subtotal) => 10m;
}