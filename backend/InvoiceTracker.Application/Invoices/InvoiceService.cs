using InvoiceTracker.Application.Clients;
using InvoiceTracker.Domain;

namespace InvoiceTracker.Application.Invoices;

public class InvoiceService(IInvoiceRepository invoices, IClientRepository clients, TimeProvider clock)
{
    private DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public async Task<List<InvoiceListItemDto>> ListAsync(DisplayStatus? status)
    {
        var today = Today;
        return (await invoices.ListAsync(status, today)).Select(i => InvoiceListItemDto.From(i, today)).ToList();
    }

    public async Task<InvoiceSummaryDto> SummaryAsync()
    {
        // The totals are calculated in C#, because SQLite has no decimal type to add them up exactly.
        var today = Today;
        var all = await invoices.ListAsync(null, today);
        var sent = all.Where(i => i.Status == InvoiceStatus.Sent).ToList();

        return new InvoiceSummaryDto(
            Outstanding: sent.Sum(i => i.Total),
            Overdue: sent.Where(i => i.IsOverdue(today)).Sum(i => i.Total),
            PaidThisYear: all.Where(i => i.PaidOn?.Year == today.Year).Sum(i => i.Total),
            Drafts: all.Count(i => i.Status == InvoiceStatus.Draft));
    }

    public async Task<InvoiceDto> GetAsync(int id) => InvoiceDto.From(await FindAsync(id), Today);

    public async Task<InvoiceDto> CreateAsync(SaveInvoiceRequest request)
    {
        await EnsureClientExistsAsync(request.ClientId);
        var invoice = new Invoice(request.ClientId, request.IssueDate, request.DueDate, request.TaxRate, request.ToLines());
        invoices.Add(invoice);
        await invoices.SaveChangesAsync();
        return await GetAsync(invoice.Id);
    }

    public async Task<InvoiceDto> UpdateAsync(int id, SaveInvoiceRequest request)
    {
        var invoice = await FindAsync(id);
        await EnsureClientExistsAsync(request.ClientId);
        invoice.Update(request.ClientId, request.IssueDate, request.DueDate, request.TaxRate, request.ToLines());
        await invoices.SaveChangesAsync();
        return await GetAsync(id);
    }

    public async Task<InvoiceDto> SendAsync(int id)
    {
        var invoice = await FindAsync(id);
        invoice.Send(await NextNumberAsync(invoice.IssueDate.Year));
        await invoices.SaveChangesAsync();
        return InvoiceDto.From(invoice, Today);
    }

    public async Task<InvoiceDto> MarkPaidAsync(int id)
    {
        var invoice = await FindAsync(id);
        invoice.MarkPaid(Today);
        await invoices.SaveChangesAsync();
        return InvoiceDto.From(invoice, Today);
    }

    public async Task DeleteAsync(int id)
    {
        var invoice = await FindAsync(id);
        invoice.EnsureDraft("deleted");
        invoices.Remove(invoice);
        await invoices.SaveChangesAsync();
    }

    /// <summary>Numbers restart each year: INV-2026-0001, INV-2026-0002 and so on.</summary>
    private async Task<string> NextNumberAsync(int year)
    {
        var prefix = $"INV-{year}-";
        var last = await invoices.LastNumberAsync(prefix);
        var next = last is null ? 1 : int.Parse(last[prefix.Length..]) + 1;
        return $"{prefix}{next:0000}";
    }

    private async Task<Invoice> FindAsync(int id) =>
        await invoices.FindAsync(id) ?? throw new NotFoundException("Invoice", id);

    private async Task EnsureClientExistsAsync(int id)
    {
        if (await clients.FindAsync(id) is null)
            throw new NotFoundException("Client", id);
    }
}
