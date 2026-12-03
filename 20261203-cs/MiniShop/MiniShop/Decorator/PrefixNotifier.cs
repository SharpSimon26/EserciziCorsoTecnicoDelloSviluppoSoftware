namespace MiniShop.Decorator;

public sealed class PrefixNotifier : INotifier
{
    private readonly INotifier _inner;

    public PrefixNotifier(INotifier inner) => _inner = inner;

    public void Send(string address, string message)
    {
        _inner.Send(address, $"[MiniShop] {message}");
    }
}
