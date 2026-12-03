namespace MiniShop.Decorator;

public sealed class EmailNotifier : INotifier
{
    public void Send(string address, string message) =>
        Console.WriteLine($"[EMAIL SIMULATA] A: {address} | {message}");
}
