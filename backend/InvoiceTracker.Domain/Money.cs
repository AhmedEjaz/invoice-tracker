namespace InvoiceTracker.Domain;

public static class Money
{
    /// <summary>Rounds to cents, with half a cent rounded up (0.125 becomes 0.13).</summary>
    public static decimal Round(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
