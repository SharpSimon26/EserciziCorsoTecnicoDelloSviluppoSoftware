namespace MiniShop.Adapter;

public interface IPaymentGateway
{
    bool Pay(decimal amountInEuro);
}
