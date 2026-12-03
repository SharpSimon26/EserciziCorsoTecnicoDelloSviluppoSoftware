namespace MiniShop.Models;

public sealed record Order(int Id, string Email, decimal Subtotal);