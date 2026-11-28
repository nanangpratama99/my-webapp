var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Sajikan wwwroot/index.html sebagai halaman utama
app.UseDefaultFiles();
app.UseStaticFiles();

// Endpoint API sederhana untuk tes
app.MapGet("/api/hello", () => new
{
    message = "Halo dari Azure!",
    serverTimeUtc = DateTime.UtcNow
});

app.Run();
