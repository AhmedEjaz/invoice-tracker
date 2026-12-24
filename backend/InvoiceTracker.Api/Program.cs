using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using InvoiceTracker.Api;
using InvoiceTracker.Application.Clients;
using InvoiceTracker.Application.Invoices;
using InvoiceTracker.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// The public demo sets this to true. See the "Live demo" section of the README.
var isDemo = builder.Configuration.GetValue<bool>("DemoMode");

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("The connection string 'Default' is missing."));

if (isDemo)
{
    builder.Services.AddHostedService<DemoResetService>();
    builder.Services.AddRateLimiter(options =>
    {
        // The demo has no login, so limit how fast its visitors can change data. The limit is shared by everyone.
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method)
                ? RateLimitPartition.GetNoLimiter("reads")
                : RateLimitPartition.GetFixedWindowLimiter("changes", _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 60,
                    Window = TimeSpan.FromMinutes(1)
                }));
    });
}

var app = builder.Build();

app.UseExceptionHandler();
if (isDemo)
    app.UseRateLimiter();

// When the app is published, the built Angular files are in wwwroot, so one site serves everything.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
app.MapGet("/api/settings", () => new { DemoMode = isDemo });

// Unknown API paths get a 404. Any other path is a page that the Angular router handles.
app.MapFallback("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

// Create or update the database, and add sample data on the first run.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    if (isDemo || app.Environment.IsDevelopment())
        await SampleData.AddIfEmptyAsync(db, DateOnly.FromDateTime(DateTime.Now));
}

app.Run();
