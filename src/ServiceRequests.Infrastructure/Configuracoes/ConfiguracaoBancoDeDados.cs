using ServiceRequests.Core.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRequests.Infrastructure.Persistencia;

namespace ServiceRequests.Infrastructure.Configuracoes;

public static class ConfiguracaoBancoDeDados
{
    public static void ConfigurarSqlite(
        this IServiceCollection servicos, string diretorioBase, string? caminhoBanco = null)
    {
        caminhoBanco ??= "data/requests.db";
        caminhoBanco = Path.GetFullPath(caminhoBanco, diretorioBase);
        Directory.CreateDirectory(Path.GetDirectoryName(caminhoBanco)!);

        var conexao = new SqliteConnectionStringBuilder { DataSource = caminhoBanco }.ToString();
        servicos.AddDbContext<PessoasDbContext>(opcoes => opcoes.UseSqlite(conexao));
        servicos.AddScoped<IPessoaRepositorio, PessoaRepositorio>();
    }

    public static async Task AplicarMigracoesAsync(this IServiceProvider servicos)
    {
        await using var escopo = servicos.CreateAsyncScope();
        var banco = escopo.ServiceProvider.GetRequiredService<PessoasDbContext>();
        await banco.Database.MigrateAsync();
    }
}
