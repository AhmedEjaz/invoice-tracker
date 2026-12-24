using InvoiceTracker.Domain;

namespace InvoiceTracker.Application.Clients;

public interface IClientRepository
{
    Task<List<Client>> ListAsync();
    Task<Client?> FindAsync(int id);
    Task<bool> HasInvoicesAsync(int id);
    void Add(Client client);
    void Remove(Client client);
    Task SaveChangesAsync();
}
