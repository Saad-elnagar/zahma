var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Root: says what this service is, and nothing more than that.
app.MapGet("/", () => Results.Ok(new
{
    service = "zahma-api",
    description = "Prototype API for Zahma. Only the health endpoint is implemented so far.",
    endpoints = new[] { "/health" }
}));

// Health: the one endpoint that exists and does real work.
app.MapGet("/health", () => Results.Ok(new HealthResponse(
    Status: "ok",
    Service: "zahma-api",
    Version: typeof(Program).Assembly.GetName().Version?.ToString() ?? "0.0.0",
    UtcTime: DateTimeOffset.UtcNow)));

app.Run();

internal sealed record HealthResponse(string Status, string Service, string Version, DateTimeOffset UtcTime);

// Makes the entry point visible to the test project so tests can host the API in-process.
public partial class Program;
