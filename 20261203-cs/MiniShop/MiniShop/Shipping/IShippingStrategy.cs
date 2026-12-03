namespace MiniShop.Shipping;

public interface IShippingStrategy
{
    decimal Calculate(decimal subtotal);
}