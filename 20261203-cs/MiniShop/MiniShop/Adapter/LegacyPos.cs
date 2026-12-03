namespace MiniShop.Adapter;

public sealed class LegacyPos
{
    public bool ChargeCents(int amountInCents)
    {
        Console.WriteLine($"[POS SIMULATO] Addebito richiesto: {amountInCents} centesimi");
        return amountInCents > 0;
    }
}
