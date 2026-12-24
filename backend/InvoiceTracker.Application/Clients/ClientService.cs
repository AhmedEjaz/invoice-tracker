using InvoiceTracker.Domain;

namespace InvoiceTracker.Application.Clients;

public class ClientService(IClientRepository clients)
{
    public async Task<List<ClientDto>> ListAsync() =>
        (await clients.ListAsync()).Select(ClientDto.From).ToList();

    public async Task<ClientDto> GetAsync(int id) => ClientDto.From(await FindAsync(id));

    public async Task<ClientDto> CreateAsync(SaveClientRequest request)
    {
        var client = new Client(request.Name, request.Email, request.TaxNumber);
        clients.Add(client);
        await clients.SaveChangesAsync();
        return ClientDto.From(client);
    }

    public async Task<ClientDto> UpdateAsync(int id, SaveClientRequest request)
    {
        var client = await FindAsync(id);
        client.Update(request.Name, request.Email, request.TaxNumber);
        await clients.SaveChangesAsync();
        return ClientDto.From(client);
    }

    public async Task DeleteAsync(int id)
    {
        var client = await FindAsync(id);
        if (await clients.HasInvoicesAsync(id))
            throw new BusinessRuleException("This client has invoices, so it can't be deleted.");

        clients.Remove(client);
        await clients.SaveChangesAsync();
    }

    private async Task<Client> FindAsync(int id) =>
        await clients.FindAsync(id) ?? throw new NotFoundException("Client", id);
}
