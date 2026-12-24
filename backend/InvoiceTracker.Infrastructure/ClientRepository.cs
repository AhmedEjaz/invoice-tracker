using InvoiceTracker.Application.Clients;
using InvoiceTracker.Domain;
using Microsoft.EntityFrameworkCore;

namespace InvoiceTracker.Infrastructure;

public class ClientRepository(AppDbContext db) : IClientRepository
{
    public Task<List<Client>> ListAsync() => db.Clients.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public Task<Client?> FindAsync(int id) => db.Clients.FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> HasInvoicesAsync(int id) => db.Invoices.AnyAsync(i => i.ClientId == id);

    public void Add(Client client) => db.Clients.Add(client);

    public void Remove(Client client) => db.Clients.Remove(client);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
