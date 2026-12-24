namespace InvoiceTracker.Domain;

/// <summary>
/// An invoice and its lines. All changes go through the methods below,
/// so an invoice can't end up in a state that breaks the rules.
/// </summary>
public class Invoice
{
    private readonly List<InvoiceLine> _lines = [];

    public int Id { get; private set; }

    /// <summary>Given when the invoice is sent, so deleted drafts leave no gaps in the sequence.</summary>
    public string? Number { get; private set; }

    public int ClientId { get; private set; }
    public Client? Client { get; private set; }
    public DateOnly IssueDate { get; private set; }
    public DateOnly DueDate { get; private set; }

    /// <summary>A percentage, for example 23 for 23%.</summary>
    public decimal TaxRate { get; private set; }

    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Draft;
    public DateOnly? PaidOn { get; private set; }
    public IReadOnlyList<InvoiceLine> Lines => _lines;

    public decimal Subtotal => _lines.Sum(line => line.Total);
    public decimal Tax => Money.Round(Subtotal * TaxRate / 100);
    public decimal Total => Subtotal + Tax;

    private Invoice() { } // Used by Entity Framework.

    public Invoice(int clientId, DateOnly issueDate, DateOnly dueDate, decimal taxRate, IEnumerable<InvoiceLine> lines) =>
        Update(clientId, issueDate, dueDate, taxRate, lines);

    public void Update(int clientId, DateOnly issueDate, DateOnly dueDate, decimal taxRate, IEnumerable<InvoiceLine> lines)
    {
        EnsureDraft("edited");
        if (dueDate < issueDate)
            throw new BusinessRuleException("The due date can't be before the issue date.");
        if (taxRate is < 0 or > 100)
            throw new BusinessRuleException("The tax rate must be between 0 and 100.");

        ClientId = clientId;
        IssueDate = issueDate;
        DueDate = dueDate;
        TaxRate = taxRate;
        _lines.Clear();
        _lines.AddRange(lines);
    }

    public void Send(string number)
    {
        EnsureDraft("sent");
        if (_lines.Count == 0)
            throw new BusinessRuleException("Add at least one line before sending the invoice.");

        Number = number;
        Status = InvoiceStatus.Sent;
    }

    public void MarkPaid(DateOnly paidOn)
    {
        if (Status != InvoiceStatus.Sent)
            throw new BusinessRuleException("Only sent invoices can be marked as paid.");

        PaidOn = paidOn;
        Status = InvoiceStatus.Paid;
    }

    public bool IsOverdue(DateOnly today) => Status == InvoiceStatus.Sent && DueDate < today;

    public void EnsureDraft(string action)
    {
        if (Status != InvoiceStatus.Draft)
            throw new BusinessRuleException($"Only draft invoices can be {action}.");
    }
}
