namespace InvoiceTracker.Domain;

/// <summary>
/// The stored status. "Overdue" is not here because it depends on today's date:
/// see <see cref="Invoice.IsOverdue"/>.
/// </summary>
public enum InvoiceStatus
{
    Draft,
    Sent,
    Paid
}
