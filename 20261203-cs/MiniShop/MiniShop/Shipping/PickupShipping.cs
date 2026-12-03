namespace MiniShop.Shipping;

public sealed class PickupShipping : IShippingStrategy
{
    public decimal Calculate(decimal subtotal) => 0m;
}