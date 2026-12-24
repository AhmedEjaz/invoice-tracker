using InvoiceTracker.Application.Invoices;
using InvoiceTracker.Domain;
using Microsoft.EntityFrameworkCore;

namespace InvoiceTracker.Infrastructure;

public class InvoiceRepository(AppDbContext db) : IInvoiceRepository
{
    public Task<List<Invoice>> ListAsync(DisplayStatus? status, DateOnly today)
    {
        var query = db.Invoices.AsNoTracking().Include(i => i.Client).Include(i => i.Lines).AsQueryable();

        query = status switch
        {
            DisplayStatus.Draft => query.Where(i => i.Status == InvoiceStatus.Draft),
            DisplayStatus.Sent => query.Where(i => i.Status == InvoiceStatus.Sent && i.DueDate >= today),
            DisplayStatus.Overdue => query.Where(i => i.Status == InvoiceStatus.Sent && i.DueDate < today),
            DisplayStatus.Paid => query.Where(i => i.Status == InvoiceStatus.Paid),
            _ => query
        };

        return query.OrderByDescending(i => i.IssueDate).ThenByDescending(i => i.Id).ToListAsync();
    }

    public Task<Invoice?> FindAsync(int id) =>
        db.Invoices.Include(i => i.Client).Include(i => i.Lines).FirstOrDefaultAsync(i => i.Id == id);

    public Task<string?> LastNumberAsync(string prefix) =>
        db.Invoices.Where(i => i.Number != null && i.Number.StartsWith(prefix)).MaxAsync(i => i.Number);

    public void Add(Invoice invoice) => db.Invoices.Add(invoice);

    public void Remove(Invoice invoice) => db.Invoices.Remove(invoice);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
