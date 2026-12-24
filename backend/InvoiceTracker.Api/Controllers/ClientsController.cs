using InvoiceTracker.Application.Clients;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceTracker.Api.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController(ClientService clients) : ControllerBase
{
    [HttpGet]
    public Task<List<ClientDto>> List() => clients.ListAsync();

    [HttpGet("{id:int}")]
    public Task<ClientDto> Get(int id) => clients.GetAsync(id);

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(SaveClientRequest request)
    {
        var client = await clients.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = client.Id }, client);
    }

    [HttpPut("{id:int}")]
    public Task<ClientDto> Update(int id, SaveClientRequest request) => clients.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await clients.DeleteAsync(id);
        return NoContent();
    }
}
