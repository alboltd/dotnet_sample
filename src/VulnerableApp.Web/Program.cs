// Program.cs - minimal ASP.NET Core entry point.
// Wires up controllers and exposes endpoints that exercise the vulnerable
// libraries below so SAST/DAST tooling sees them as actually-used.
//
// WARNING: this app is INTENTIONALLY INSECURE. Do not deploy.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    // Force Newtonsoft.Json (the vulnerable one) instead of System.Text.Json
    .AddNewtonsoftJson();

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => new
{
    status = "ok",
    service = "vulnerable-dotnet-sample",
    warning = "This service uses intentionally vulnerable dependencies."
});

app.Run();
