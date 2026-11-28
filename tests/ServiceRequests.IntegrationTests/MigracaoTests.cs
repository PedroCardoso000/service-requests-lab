using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ServiceRequests.Infrastructure.Persistencia;
using ServiceRequests.Core.Aggregates.PessoaAggregate;

namespace ServiceRequests.IntegrationTests;

public class MigracaoTests
{
    [Fact]
    public async Task SimplificarCadastro_DevePreservarIdNomeEmailNaMigracaoENaReversao()
    {
        // Preparação: simula um cadastro criado pela versão anterior, em inglês.
        await using var conexao = new SqliteConnection("Data Source=:memory:");
        await conexao.OpenAsync();
        var opcoes = new DbContextOptionsBuilder<PessoasDbContext>().UseSqlite(conexao).Options;
        await using var banco = new PessoasDbContext(opcoes);
        var migrador = banco.GetService<IMigrator>();
        await migrador.MigrateAsync("20261105131206_AddPeople");
        var id = Guid.NewGuid();
        var versao = Guid.NewGuid();
        var dataCriacao = DateTime.UtcNow;
        await banco.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO People (Id, Name, Email, CreatedAt, Version)
            VALUES ({id}, {"Ana"}, {"ana@example.com"}, {dataCriacao}, {versao});
            """);

        // Ação: aplica todas as migrações, incluindo a simplificação.
        await migrador.MigrateAsync();

        // Verificação: os dados do cadastro permanecem após remover os campos auxiliares.
        var pessoa = await banco.Pessoas.AsNoTracking().SingleAsync();
        Assert.Equal(id, pessoa.Id);
        Assert.Equal("Ana", pessoa.Nome!.Valor);
        Assert.Equal("ana@example.com", pessoa.Email!.Valor);
        Assert.False(banco.Database.HasPendingModelChanges());

        await migrador.MigrateAsync("20261105131206_AddPeople");
        await using var comando = conexao.CreateCommand();
        comando.CommandText = "SELECT Name FROM People";
        Assert.Equal("Ana", await comando.ExecuteScalarAsync());
        await migrador.MigrateAsync();
        Assert.Equal(id, (await banco.Pessoas.AsNoTracking().SingleAsync()).Id);
    }

    [Fact]
    public async Task AplicarMigracoes_DevePreservarSolicitacoesLegadasEPermitirCadastroDePessoas()
    {
        await using var conexao = new SqliteConnection("Data Source=:memory:");
        await conexao.OpenAsync();
        var opcoes = new DbContextOptionsBuilder<PessoasDbContext>().UseSqlite(conexao).Options;
        await using var banco = new PessoasDbContext(opcoes);
        var migrador = banco.GetService<IMigrator>();
        await migrador.MigrateAsync("20261027213117_InitialCreate");
        await banco.Database.ExecuteSqlRawAsync("""
            INSERT INTO Requests (Id, Title, Description, Category, Priority, CreatedAt, RequesterId, Status, Version)
            VALUES ('legacy-id', 'Preservar', 'Dados antigos', 'SuporteDeTI', 'Alta', '2026-10-27', 'solicitante-1', 'Criada', 'legacy-versao');
            """);
        await migrador.MigrateAsync();
        Assert.False(banco.Database.HasPendingModelChanges());
        banco.Pessoas.Add(Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com")));
        await banco.SaveChangesAsync();
        banco.ChangeTracker.Clear();
        Assert.Equal("Ana", (await banco.Pessoas.SingleAsync()).Nome!.Valor);
        await using var comando = conexao.CreateCommand();
        comando.CommandText = "SELECT Title FROM Requests WHERE Id = 'legacy-id'";
        Assert.Equal("Preservar", await comando.ExecuteScalarAsync());
        await migrador.MigrateAsync("20261027213117_InitialCreate");
        Assert.Equal("Preservar", await comando.ExecuteScalarAsync());
    }
}
