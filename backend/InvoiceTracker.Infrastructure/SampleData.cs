using InvoiceTracker.Domain;
using Microsoft.EntityFrameworkCore;

namespace InvoiceTracker.Infrastructure;

/// <summary>Made-up clients and invoices, so the app has something to show on the first run.</summary>
public static class SampleData
{
    /// <summary>Deletes everything and adds the sample data again.</summary>
    public static async Task ResetAsync(AppDbContext db, DateOnly today)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Invoices.ExecuteDeleteAsync(); // Their lines are deleted with them.
        await db.Clients.ExecuteDeleteAsync();
        await AddIfEmptyAsync(db, today);
        await transaction.CommitAsync();
    }

    public static async Task AddIfEmptyAsync(AppDbContext db, DateOnly today)
    {
        if (await db.Clients.AnyAsync())
            return;

        var bakery = new Client("Example Bakery", "hello@bakery.example", "PT000000001");
        var studio = new Client("Sample Studio", "accounts@studio.example", null);
        var travel = new Client("Demo Travel", "office@travel.example", "PT000000002");
        db.Clients.AddRange(bakery, studio, travel);
        await db.SaveChangesAsync();

        var paid = new Invoice(bakery.Id, today.AddDays(-60), today.AddDays(-30), 23,
            [new("Website design", 1, 850), new("Photo editing (hours)", 6, 35)]);
        var overdue = new Invoice(studio.Id, today.AddDays(-45), today.AddDays(-15), 23,
            [new("Booking page development (hours)", 24, 40)]);
        var sent = new Invoice(travel.Id, today.AddDays(-7), today.AddDays(23), 23,
            [new("API integration (hours)", 18.5m, 42), new("Hosting setup", 1, 120)]);
        var draft = new Invoice(bakery.Id, today, today.AddDays(30), 23,
            [new("Monthly maintenance", 1, 150)]);

        // Numbers restart each year, so count within each invoice's own year.
        var countByYear = new Dictionary<int, int>();
        foreach (var invoice in new[] { paid, overdue, sent })
        {
            var year = invoice.IssueDate.Year;
            countByYear[year] = countByYear.GetValueOrDefault(year) + 1;
            invoice.Send($"INV-{year}-{countByYear[year]:0000}");
        }
        paid.MarkPaid(today.AddDays(-35));

        db.Invoices.AddRange(paid, overdue, sent, draft);
        await db.SaveChangesAsync();
    }
}
