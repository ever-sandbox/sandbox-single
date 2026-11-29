var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/", () => "serviço de exemplo (v2)");
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.Run();
