using System.Text.Json;
using Kyc.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);
builder.Services.AddDbContext<KycDbContext>(o => o.UseSqlite(
    builder.Configuration.GetConnectionString("Kyc") ?? "Data Source=kyc.db"));
builder.Services.AddHttpClient<CustomerDataClient>(http =>
{
    http.BaseAddress = new Uri(builder.Configuration["CustomerApi:BaseUrl"]!);
    http.Timeout = TimeSpan.FromSeconds(15);
}).RemoveAllLoggers();
builder.Services.AddScoped<KycAggregationService>();
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.AspNetCore.Routing", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.None);

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<KycDbContext>().Database.EnsureCreatedAsync();

app.MapGet("/kyc-data/{ssn}", async (string ssn, KycAggregationService service,
    ILogger<Program> logger, CancellationToken ct) =>
{
    try
    {
        var customer = await service.GetAsync(ssn, ct);
        return customer is null
            ? Results.NotFound(new { error = "Customer data not found for the provided SSN." })
            : Results.Ok(customer);
    }
    catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
    catch (Exception ex)
    {
        // Do not log exception messages or request paths containing customer identifiers.
        logger.LogError("KYC request failed: {ErrorType}, upstream status: {Status}",
            ex.GetType().Name, (ex as HttpRequestException)?.StatusCode);
        return Results.Json(new { error = "An unexpected error occurred while processing the request." },
            statusCode: 500);
    }
});
app.Run();
