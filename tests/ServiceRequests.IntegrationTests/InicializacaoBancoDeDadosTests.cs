using System.Net;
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
