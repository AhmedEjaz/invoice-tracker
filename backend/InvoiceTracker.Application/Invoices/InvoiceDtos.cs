using System.ComponentModel.DataAnnotations;
using InvoiceTracker.Domain;

namespace InvoiceTracker.Application.Invoices;

/// <summary>The status shown to the user, which adds Overdue to the stored statuses.</summary>
public enum DisplayStatus
{
    Draft,
    Sent,
    Overdue,
    Paid
}

public record InvoiceListItemDto(
    int Id, string? Number, string ClientName, DateOnly IssueDate, DateOnly DueDate, DisplayStatus Status, decimal Total)
{
    public static InvoiceListItemDto From(Invoice invoice, DateOnly today) => new(
        invoice.Id, invoice.Number, invoice.Client!.Name, invoice.IssueDate, invoice.DueDate,
        invoice.DisplayStatus(today), invoice.Total);
}

public record InvoiceLineDto(string Description, decimal Quantity, decimal UnitPrice, decimal Total);

public record InvoiceDto(
    int Id, string? Number, int ClientId, string ClientName, string ClientEmail, string? ClientTaxNumber,
    DateOnly IssueDate, DateOnly DueDate, DateOnly? PaidOn, DisplayStatus Status,
    decimal TaxRate, decimal Subtotal, decimal Tax, decimal Total, List<InvoiceLineDto> Lines)
{
    public static InvoiceDto From(Invoice invoice, DateOnly today) => new(
        invoice.Id, invoice.Number, invoice.ClientId, invoice.Client!.Name, invoice.Client.Email, invoice.Client.TaxNumber,
        invoice.IssueDate, invoice.DueDate, invoice.PaidOn, invoice.DisplayStatus(today),
        invoice.TaxRate, invoice.Subtotal, invoice.Tax, invoice.Total,
        invoice.Lines.Select(l => new InvoiceLineDto(l.Description, l.Quantity, l.UnitPrice, l.Total)).ToList());
}

/// <summary>Outstanding includes overdue invoices.</summary>
public record InvoiceSummaryDto(decimal Outstanding, decimal Overdue, decimal PaidThisYear, int Drafts);

public record SaveInvoiceLineRequest(
    [Required, StringLength(200)] string Description,
    [Range(0.01, 100_000)] decimal Quantity,
    [Range(0, 1_000_000)] decimal UnitPrice);

public record SaveInvoiceRequest(
    [Range(1, int.MaxValue, ErrorMessage = "Choose a client.")] int ClientId,
    DateOnly IssueDate,
    DateOnly DueDate,
    [Range(0, 100)] decimal TaxRate,
    [Required, MaxLength(50)] List<SaveInvoiceLineRequest> Lines) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (DueDate < IssueDate)
            yield return new ValidationResult("The due date can't be before the issue date.", [nameof(DueDate)]);
    }

    public IEnumerable<InvoiceLine> ToLines() =>
        Lines.Select(l => new InvoiceLine(l.Description, l.Quantity, l.UnitPrice));
}

public static class InvoiceExtensions
{
    public static DisplayStatus DisplayStatus(this Invoice invoice, DateOnly today) => invoice.Status switch
    {
        InvoiceStatus.Draft => Invoices.DisplayStatus.Draft,
        InvoiceStatus.Paid => Invoices.DisplayStatus.Paid,
        _ => invoice.IsOverdue(today) ? Invoices.DisplayStatus.Overdue : Invoices.DisplayStatus.Sent
    };
}
