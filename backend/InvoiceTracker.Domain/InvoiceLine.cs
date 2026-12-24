namespace InvoiceTracker.Domain;

public class InvoiceLine
{
    public int Id { get; private set; }
    public string Description { get; private set; } = "";
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    public decimal Total => Money.Round(Quantity * UnitPrice);

    private InvoiceLine() { } // Used by Entity Framework.

    public InvoiceLine(string description, decimal quantity, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new BusinessRuleException("Each line needs a description.");
        if (quantity <= 0)
            throw new BusinessRuleException("The quantity must be more than zero.");
        if (unitPrice < 0)
            throw new BusinessRuleException("The unit price can't be negative.");

        Description = description.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
