using System.ComponentModel.DataAnnotations;
using InvoiceTracker.Domain;

namespace InvoiceTracker.Application.Clients;

public record ClientDto(int Id, string Name, string Email, string? TaxNumber)
{
    public static ClientDto From(Client client) =>
        new(client.Id, client.Name, client.Email, client.TaxNumber);
}

public record SaveClientRequest(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress, StringLength(200)] string Email,
    [StringLength(30)] string? TaxNumber);
