using InvoiceTracker.Application.Invoices;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceTracker.Api.Controllers;

[ApiController]
[Route("api/invoices")]
public class InvoicesController(InvoiceService invoices) : ControllerBase
{
    [HttpGet]
    public Task<List<InvoiceListItemDto>> List(DisplayStatus? status) => invoices.ListAsync(status);

    [HttpGet("summary")]
    public Task<InvoiceSummaryDto> Summary() => invoices.SummaryAsync();

    [HttpGet("{id:int}")]
    public Task<InvoiceDto> Get(int id) => invoices.GetAsync(id);

    [HttpPost]
    public async Task<ActionResult<InvoiceDto>> Create(SaveInvoiceRequest request)
    {
        var invoice = await invoices.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = invoice.Id }, invoice);
    }

    [HttpPut("{id:int}")]
    public Task<InvoiceDto> Update(int id, SaveInvoiceRequest request) => invoices.UpdateAsync(id, request);

    [HttpPost("{id:int}/send")]
    public Task<InvoiceDto> Send(int id) => invoices.SendAsync(id);

    [HttpPost("{id:int}/pay")]
    public Task<InvoiceDto> MarkPaid(int id) => invoices.MarkPaidAsync(id);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await invoices.DeleteAsync(id);
        return NoContent();
    }
}
