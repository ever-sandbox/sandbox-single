// Serviço de exemplo do sandbox (caminho até produção, ADR 0034).
var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/", () => "serviço de exemplo");
app.MapGet("/health", () => Results.Ok(new { status = "ok", servico = "root", fila = true, portal = true, hotfix = 1 }));
app.Run();
