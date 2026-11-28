using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRequests.Core.Aggregates.PessoaAggregate;
using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;
using ServiceRequests.Core.Interfaces;
using ServiceRequests.Infrastructure.Configuracoes;
using ServiceRequests.Infrastructure.Persistencia;

namespace ServiceRequests.IntegrationTests;

public class ConfiguracaoSqliteTests
{
    [Fact]
    public async Task SemCaminhoExplicito_DevePersistirPessoasNoBancoPadrao()
    {
        var diretorio = Directory.CreateTempSubdirectory("pessoas-configuracao-");
        string? conexao = null;
        try
        {
            var servicos = new ServiceCollection();
            servicos.ConfigurarSqlite(diretorio.FullName);
            await using var provedor = servicos.BuildServiceProvider();
            await provedor.AplicarMigracoesAsync();
            await using var escopo = provedor.CreateAsyncScope();
            var banco = escopo.ServiceProvider.GetRequiredService<PessoasDbContext>();
            conexao = banco.Database.GetConnectionString();
            var caminhoEsperado = Path.Combine(diretorio.FullName, "data", "requests.db");
            Assert.Equal(caminhoEsperado, banco.Database.GetDbConnection().DataSource);
            Assert.True(File.Exists(caminhoEsperado));

            var repositorio = escopo.ServiceProvider.GetRequiredService<IPessoaRepositorio>();
            var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));
            await repositorio.AdicionarAsync(pessoa, CancellationToken.None);
            banco.ChangeTracker.Clear();

            var salva = await repositorio.BuscarPorIdAsync(pessoa.Id, CancellationToken.None);
            Assert.NotNull(salva);
            Assert.Equal("Ana", salva.Nome!.Valor);
            Assert.Equal("ana@example.com", salva.Email!.Valor);
        }
        finally
        {
            if (conexao is not null)
            {
                using var pool = new SqliteConnection(conexao);
                SqliteConnection.ClearPool(pool);
            }
            diretorio.Delete(recursive: true);
        }
    }
}
