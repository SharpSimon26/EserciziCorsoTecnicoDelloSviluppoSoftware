namespace MiniShop.Shipping;

public sealed class StandardShipping : IShippingStrategy
{
    public decimal Calculate(decimal subtotal) => subtotal >= 50m ? 0m : 5m;
}