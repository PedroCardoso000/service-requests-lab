using ServiceRequests.Api.Endpoints;
using ServiceRequests.Api.Configuracoes;

var construtor = WebApplication.CreateBuilder(args);
construtor.Services.ConfigurarHttp();
construtor.Services.ConfigurarSwagger();

construtor.ConfigurarBancoDeDados();
construtor.Services.ConfigurarMediator();

var aplicacao = construtor.Build();
await aplicacao.InicializarBancoDeDadosAsync();
if (aplicacao.Configuration.GetValue<bool>("Database:MigrateOnly"))
{
    return;
}
aplicacao.UseExceptionHandler();
aplicacao.UseStatusCodePages();
aplicacao.UsarSwagger();
aplicacao.MapGet("/health", () => Results.Ok(new { status = "ok" }));
aplicacao.MapearEndpoints();
await aplicacao.RunAsync();
