// Serviço de exemplo do sandbox (reconstrução sem mudança de versão).
var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/", () => "serviço de exemplo");
app.MapGet("/health", () => Results.Ok(new { ERRO_DE_SINTAXE_PROPOSITAL status = "ok", servico = "root", fila = true, portal = true, hotfix = 1 }));
app.Run();
