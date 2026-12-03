using System.Globalization;
using System.Text;
using MiniShop.Adapter;
using MiniShop.Decorator;
using MiniShop.Factory;
using MiniShop.Models;
using MiniShop.Observer;
using MiniShop.Shipping;

// MiniShop: dimostrazione didattica di cinque design pattern in un solo file.
// Tutti gli invii e i pagamenti sono simulati: nessun servizio esterno.
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("it-IT");
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("MINISHOP - Demo Design Pattern");


// -----------------------------------------------------------------------------
// 1. STRATEGY: diversi algoritmi di spedizione, stessa interfaccia.
// -----------------------------------------------------------------------------
Console.Write("Spedizione [standard/express/pickup]: ");
string? shippingChoice = Console.ReadLine()?.Trim().ToLowerInvariant();
/*
IShippingStrategy shipping = shippingChoice == "express"
    ? new ExpressShipping()
    : new StandardShipping();
*/

IShippingStrategy shipping = shippingChoice switch
{
    "express" => new ExpressShipping(),
    "standard" => new StandardShipping(),
    "pickup" => new PickupShipping(),
    _ => new ExpressShipping()
};



Console.Write("Ricevuta [testo/html/compact]: ");
string? receiptChoice = Console.ReadLine()?.Trim().ToLowerInvariant();
/*
ReceiptCreator receiptCreator = receiptChoice == "html"
    ? new HtmlReceiptCreator()
    : new TextReceiptCreator();
*/

ReceiptCreator receiptCreator = receiptChoice switch
{
    "html" => new HtmlReceiptCreator(),
    "text" => new TextReceiptCreator(),
    "compact" => new CompactReceiptCreator(),
    _ => new TextReceiptCreator()
};

var order = new Order(101, "allievo@example.it", 45m);
IPaymentGateway payment = new PosAdapter(new LegacyPos());
//INotifier notifier = new LoggingNotifier(new EmailNotifier());
INotifier notifier = new LoggingNotifier(new PrefixNotifier(new EmailNotifier()));

// Primo subscriber
var checkout = new CheckoutService(shipping, payment);
checkout.OrderCompleted += (_, e) =>
    notifier.Send(e.Order.Email, $"Ordine {e.Order.Id} confermato: {e.Total:0.00} EUR");

// Secondo subscriber: l'ordine non conosce il registro di audit.
checkout.OrderCompleted += (_, e) =>
    Console.WriteLine($"[AUDIT] Ordine {e.Order.Id} completato");

decimal paidTotal = checkout.PlaceOrder(order);
Console.WriteLine(receiptCreator.IssueReceipt(order, paidTotal));
