using System.Net;
using System.Diagnostics;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRequests.Api.Endpoints.Pessoas;
using ServiceRequests.Api.Endpoints.Pessoas.Criar;
using ServiceRequests.Infrastructure.Configuracoes;
using ServiceRequests.Infrastructure.Persistencia;
using ServiceRequests.IntegrationTests.Suporte;

namespace ServiceRequests.IntegrationTests;

public class InicializacaoBancoDeDadosTests
{
    [Fact]
    public async Task SomenteMigracoes_DevePrepararBancoEPreservarCadastroSemIniciarServidor()
    {
        var caminhoBanco = Path.Combine(Path.GetTempPath(), $"pessoas-migracoes-{Guid.NewGuid():N}.db");
        try
        {
            await ExecutarSomenteMigracoesAsync(caminhoBanco);
            var opcoes = new DbContextOptionsBuilder<PessoasDbContext>()
                .UseSqlite($"Data Source={caminhoBanco};Pooling=False").Options;
            await using var banco = new PessoasDbContext(opcoes);
            Assert.Empty(await banco.Database.GetPendingMigrationsAsync());
            var pessoa = ServiceRequests.Core.Aggregates.PessoaAggregate.Pessoa.Criar(null, null);
            banco.Pessoas.Add(pessoa);
            await banco.SaveChangesAsync();
            banco.ChangeTracker.Clear();

            await ExecutarSomenteMigracoesAsync(caminhoBanco);

            Assert.Equal(pessoa.Id, (await banco.Pessoas.SingleAsync()).Id);
        }
        finally
        {
            foreach (var sufixo in new[] { "", "-wal", "-shm" })
                File.Delete(caminhoBanco + sufixo);
        }
    }

    private static async Task ExecutarSomenteMigracoesAsync(string caminhoBanco)
    {
        var inicio = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        inicio.ArgumentList.Add(typeof(Program).Assembly.Location);
        inicio.ArgumentList.Add("--Database:MigrateOnly=true");
        inicio.ArgumentList.Add($"--Database:Path={caminhoBanco}");
        using var processo = Process.Start(inicio)!;
        var saida = processo.StandardOutput.ReadToEndAsync();
        var erro = processo.StandardError.ReadToEndAsync();
        using var prazo = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            await processo.WaitForExitAsync(prazo.Token);
            Assert.True(processo.ExitCode == 0, $"{await saida}\n{await erro}");
        }
        finally
        {
            if (!processo.HasExited)
            {
                processo.Kill(entireProcessTree: true);
                await processo.WaitForExitAsync();
            }
        }
    }

    [Fact]
    public async Task IniciarComMigracoes_DevePrepararBancoEPreservarCadastroAoReaplicar()
    {
        using var aplicacao = new AplicacaoDeTeste(aplicarMigracoes: true);
        // CreateClient inicia a API sem executar a migração manual do helper CriarCliente.
        using var cliente = aplicacao.CreateClient();

        using var resposta = await cliente.PostAsJsonAsync("/pessoas", new { nome = "Ana", email = "ana@example.com" });
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var criada = await resposta.Content.ReadFromJsonAsync<CriarPessoaResposta>();

        await aplicacao.Services.AplicarMigracoesAsync();

        var pessoa = await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{criada!.Id}");
        Assert.Equal("Ana", pessoa!.Nome);
        Assert.Equal("ana@example.com", pessoa.Email);
        using var escopo = aplicacao.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<PessoasDbContext>();
        Assert.Empty(await banco.Database.GetPendingMigrationsAsync());
    }

    [Fact]
    public async Task IniciarSemOpcao_DeveManterMigracoesManuais()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CreateClient();
        using var resposta = await cliente.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        using var escopo = aplicacao.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<PessoasDbContext>();
        Assert.Empty(await banco.Database.GetAppliedMigrationsAsync());
        Assert.NotEmpty(await banco.Database.GetPendingMigrationsAsync());
    }
}
