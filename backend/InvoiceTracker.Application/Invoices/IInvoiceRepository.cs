using InvoiceTracker.Domain;

namespace InvoiceTracker.Application.Invoices;

public interface IInvoiceRepository
{
    /// <summary>Returns the newest invoices first. A null status returns all of them.</summary>
    Task<List<Invoice>> ListAsync(DisplayStatus? status, DateOnly today);
    Task<Invoice?> FindAsync(int id);

    /// <summary>Returns the highest number that starts with the prefix, or null when there is none.</summary>
    Task<string?> LastNumberAsync(string prefix);
    void Add(Invoice invoice);
    void Remove(Invoice invoice);
    Task SaveChangesAsync();
}
