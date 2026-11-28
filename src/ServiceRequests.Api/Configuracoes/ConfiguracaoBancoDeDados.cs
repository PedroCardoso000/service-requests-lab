using ServiceRequests.Infrastructure.Configuracoes;

namespace ServiceRequests.Api.Configuracoes;

public static class ConfiguracaoBancoDeDados
{
    public static void ConfigurarBancoDeDados(this WebApplicationBuilder construtor)
    {
        construtor.Services.ConfigurarSqlite(
            construtor.Environment.ContentRootPath,
            construtor.Configuration["Database:Path"]);
    }

    public static async Task InicializarBancoDeDadosAsync(this WebApplication aplicacao)
    {
        var somenteMigracoes = aplicacao.Configuration.GetValue<bool>("Database:MigrateOnly");
        var migrarAoIniciar = aplicacao.Configuration.GetValue<bool>("Database:ApplyMigrations");

        if (somenteMigracoes || migrarAoIniciar)
        {
            await aplicacao.Services.AplicarMigracoesAsync();
        }
    }
}
