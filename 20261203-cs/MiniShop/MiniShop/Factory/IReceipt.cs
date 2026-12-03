using MiniShop.Models;

namespace MiniShop.Factory;

public interface IReceipt
{
    string Render(Order order, decimal total);
}
