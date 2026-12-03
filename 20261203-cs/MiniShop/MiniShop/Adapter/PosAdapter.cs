namespace MiniShop.Adapter;

public sealed class PosAdapter : IPaymentGateway
{
    private readonly LegacyPos _legacy;

    public PosAdapter(LegacyPos legacy) => _legacy = legacy;

    public bool Pay(decimal amountInEuro)
    {
        // Rimuovendo il controllo non viene più verificata la correttezza dei
        // valori passati come parametro
        if (amountInEuro <= 0m || decimal.Round(amountInEuro, 2) != amountInEuro)
            throw new ArgumentOutOfRangeException(nameof(amountInEuro),
                "L'importo deve essere positivo e avere al massimo due decimali.");

        int cents = checked((int)(amountInEuro * 100m));
        return _legacy.ChargeCents(cents);
    }
}
