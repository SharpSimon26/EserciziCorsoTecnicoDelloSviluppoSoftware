namespace MiniShop.Decorator;

public interface INotifier
{
    void Send(string address, string message);
}