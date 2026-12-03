using MiniShop.Adapter;
using MiniShop.Models;
using MiniShop.Shipping;

namespace MiniShop.Observer;

public sealed class CheckoutService
{
    private readonly IShippingStrategy _shipping;
    private readonly IPaymentGateway _payment;

    public event EventHandler<OrderCompletedEventArgs>? OrderCompleted;

    public CheckoutService(IShippingStrategy shipping, IPaymentGateway payment)
    {
        _shipping = shipping;
        _payment = payment;
    }

    public decimal PlaceOrder(Order order)
    {
        if (order.Subtotal <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(order), "Totale non valido.");
        }

        decimal total = order.Subtotal + _shipping.Calculate(order.Subtotal);

        if (!_payment.Pay(total))
        {
            throw new InvalidOperationException("Pagamento simulato non autorizzato.");
        }

        OrderCompleted?.Invoke(this, new OrderCompletedEventArgs(order, total));
        return total;
    }
}
