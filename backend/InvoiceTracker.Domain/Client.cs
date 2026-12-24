namespace InvoiceTracker.Domain;

public class Client
{
    public int Id { get; private set; }
    public string Name { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string? TaxNumber { get; private set; }

    private Client() { } // Used by Entity Framework.

    public Client(string name, string email, string? taxNumber) => Update(name, email, taxNumber);

    public void Update(string name, string email, string? taxNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessRuleException("A client needs a name.");

        Name = name.Trim();
        Email = email.Trim();
        TaxNumber = string.IsNullOrWhiteSpace(taxNumber) ? null : taxNumber.Trim();
    }
}
