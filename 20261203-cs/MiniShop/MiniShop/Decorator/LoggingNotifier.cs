namespace MiniShop.Decorator;

public sealed class LoggingNotifier : INotifier
{
    private readonly INotifier _inner;

    public LoggingNotifier(INotifier inner) => _inner = inner;

    public void Send(string address, string message)
    {
        Console.WriteLine($"[LOG] Invio notifica a {address}");
        _inner.Send(address, message);
    }
}
