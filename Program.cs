var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/", () => "serviço de exemplo");
app.MapGet("/health", () => Results.Ok(new { status = "ok", servico = "root", fila = true, portal = true }));
app.Run();
