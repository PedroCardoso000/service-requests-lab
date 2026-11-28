using System.Net;
using System.Text.Json;
using ServiceRequests.IntegrationTests.Suporte;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceRequests.Api.Endpoints.Pessoas;
using ServiceRequests.Api.Endpoints.Pessoas.Criar;
using ServiceRequests.Api.Endpoints.Pessoas.Listar;
using ServiceRequests.Infrastructure.Persistencia;

namespace ServiceRequests.IntegrationTests;

public class PessoasApiTests
{
    [Theory]
    [InlineData("id")]
    [InlineData("eventos")]
    [InlineData("isAdmin")]
    public async Task CampoExtra_DeveSerRejeitadoSemCriarOuAlterarCadastro(string campoExtra)
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var entrada = new Dictionary<string, object?>
        {
            ["nome"] = "Beatriz",
            ["email"] = "beatriz@example.com",
            [campoExtra] = Guid.NewGuid().ToString()
        };

        using var criacao = await cliente.PostAsJsonAsync("/pessoas", entrada);
        Assert.Equal(HttpStatusCode.BadRequest, criacao.StatusCode);
        Assert.Equal("application/problem+json", criacao.Content.Headers.ContentType!.MediaType);
        Assert.Empty((await cliente.GetFromJsonAsync<List<PessoaResumoResposta>>("/pessoas"))!);

        var pessoa = await CriarPessoaAsync(cliente);
        using var alteracao = await cliente.PutAsJsonAsync($"/pessoas/{pessoa.Id}", entrada);
        Assert.Equal(HttpStatusCode.BadRequest, alteracao.StatusCode);
        Assert.Equal(pessoa, await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{pessoa.Id}"));
    }

    [Fact]
    public async Task BuscarEListarPessoas_DevemExporSomenteOsCamposDefinidos()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var pessoa = await CriarPessoaAsync(cliente);

        var detalhe = await cliente.GetFromJsonAsync<JsonElement>($"/pessoas/{pessoa.Id}");
        var lista = await cliente.GetFromJsonAsync<JsonElement>("/pessoas");
        var resumo = Assert.Single(lista.EnumerateArray());

        Assert.Equal(["email", "id", "nome"], detalhe.EnumerateObject().Select(campo => campo.Name).Order().ToArray());
        Assert.Equal(["id", "nome"], resumo.EnumerateObject().Select(campo => campo.Name).Order().ToArray());
        Assert.Equal(JsonValueKind.String, detalhe.GetProperty("nome").ValueKind);
        Assert.Equal(JsonValueKind.String, detalhe.GetProperty("email").ValueKind);
        Assert.Equal(pessoa.Id, resumo.GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task RecuperarPessoaDoBanco_DeveReconstruirValoresSemRegistrarCriacao()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var pessoaCriada = await CriarPessoaAsync(cliente);

        using var escopo = aplicacao.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<PessoasDbContext>();
        var pessoa = await banco.Pessoas.AsNoTracking().SingleAsync(registro => registro.Id == pessoaCriada.Id);

        Assert.Equal("Ana", pessoa.Nome!.Valor);
        Assert.Equal("ana@example.com", pessoa.Email!.Valor);
        Assert.Empty(pessoa.Eventos);
    }

    private static async Task<PessoaResposta> CriarPessoaAsync(HttpClient cliente, string nome = "Ana")
    {
        using var resposta = await cliente.PostAsJsonAsync("/pessoas", new { nome, email = "ana@example.com" });
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var criacao = (await resposta.Content.ReadFromJsonAsync<CriarPessoaResposta>())!;
        return (await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{criacao.Id}"))!;
    }

    [Fact]
    public async Task CriarPessoa_DeveRetornar201ComEnderecoESomenteId()
    {
        // Preparação.
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var entrada = new { nome = "Ana", email = "ana@example.com" };

        // Ação.
        using var resposta = await cliente.PostAsJsonAsync("/pessoas", entrada);

        // Verificação.
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var json = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        var id = json.GetProperty("id").GetGuid();
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal(["id"], json.EnumerateObject().Select(campo => campo.Name).ToArray());
        Assert.Equal($"/pessoas/{id}", resposta.Headers.Location!.ToString());
        Assert.Null(resposta.Headers.ETag);
    }

    [Fact]
    public async Task BuscarPessoaPorId_DeveRetornarCadastroPersistido()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var pessoa = await CriarPessoaAsync(cliente);

        // Outro cliente faz uma nova requisição, com outro contexto de banco.
        using var outroCliente = aplicacao.CriarCliente();
        var pessoaEncontrada = await outroCliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{pessoa.Id}");

        Assert.Equal(pessoa, pessoaEncontrada);
    }

    [Fact]
    public async Task AlterarPessoa_DeveGravarNovosDadosSemExigirCabecalhosExtras()
    {
        // Preparação.
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var pessoa = await CriarPessoaAsync(cliente);
        var entrada = new { nome = "Beatriz", email = "beatriz@example.com" };

        // Ação.
        using var resposta = await cliente.PutAsJsonAsync($"/pessoas/{pessoa.Id}", entrada);

        // Verificação.
        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Equal("", await resposta.Content.ReadAsStringAsync());
        var pessoaAlterada = (await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{pessoa.Id}"))!;
        Assert.Equal(pessoa.Id, pessoaAlterada.Id);
        Assert.Equal(entrada.nome, pessoaAlterada.Nome);
        Assert.Equal(entrada.email, pessoaAlterada.Email);
        Assert.Equal(pessoaAlterada, await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{pessoa.Id}"));
    }

    [Fact]
    public async Task RemoverPessoa_DeveExcluirRegistroDoBanco()
    {
        // Preparação.
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var pessoa = await CriarPessoaAsync(cliente);

        // Ação.
        using var resposta = await cliente.DeleteAsync($"/pessoas/{pessoa.Id}");

        // Verificação.
        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync($"/pessoas/{pessoa.Id}")).StatusCode);
        using var escopo = aplicacao.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<PessoasDbContext>();
        Assert.False(await banco.Pessoas.AnyAsync(registro => registro.Id == pessoa.Id));
    }

    [Fact]
    public async Task ListarPessoas_DeveRetornarListaVaziaOuTodosOsCadastros()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        Assert.Empty((await cliente.GetFromJsonAsync<List<PessoaResumoResposta>>("/pessoas"))!);
        var primeiraPessoa = await CriarPessoaAsync(cliente, "Ana");
        var segundaPessoa = await CriarPessoaAsync(cliente, "Beatriz");

        var pessoas = (await cliente.GetFromJsonAsync<List<PessoaResumoResposta>>("/pessoas"))!;

        Assert.Equal(2, pessoas.Count);
        Assert.Contains(new PessoaResumoResposta(primeiraPessoa.Id, primeiraPessoa.Nome), pessoas);
        Assert.Contains(new PessoaResumoResposta(segundaPessoa.Id, segundaPessoa.Nome), pessoas);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task PessoaInexistente_DeveRetornar404(string metodo)
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        using var requisicao = new HttpRequestMessage(new HttpMethod(metodo), $"/pessoas/{Guid.NewGuid()}");
        if (metodo == "PUT")
        {
            requisicao.Content = JsonContent.Create(new { nome = "Ana", email = "ana@example.com" });
        }

        using var resposta = await cliente.SendAsync(requisicao);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        var problema = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(404, problema.GetProperty("status").GetInt32());
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(null, "ana@example.com")]
    [InlineData("Ana", null)]
    public async Task CriarEAlterarPessoa_DevemManterCamposOpcionais(string? nome, string? email)
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var entrada = new { nome, email };

        using var criacao = await cliente.PostAsJsonAsync("/pessoas", entrada);
        Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);
        var cadastro = (await criacao.Content.ReadFromJsonAsync<CriarPessoaResposta>())!;
        var pessoa = (await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{cadastro.Id}"))!;
        Assert.Equal(nome, pessoa.Nome);
        Assert.Equal(email, pessoa.Email);
        using var alteracao = await cliente.PutAsJsonAsync($"/pessoas/{pessoa.Id}", entrada);
        Assert.Equal(HttpStatusCode.NoContent, alteracao.StatusCode);
        var pessoaSalva = await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{pessoa.Id}");
        Assert.Equal(pessoa, pessoaSalva);
    }

    [Theory]
    [InlineData("", "ana@example.com", "nome")]
    [InlineData("  ", "ana@example.com", "nome")]
    [InlineData("Ana", "", "email")]
    [InlineData("Ana", "invalido", "email")]
    [InlineData("Ana", "Ana <ana@example.com>", "email")]
    public async Task ValoresInvalidos_DevemRetornar400SemCriarOuAlterarCadastro(string nome, string email, string campo)
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var entrada = new { nome, email };

        using var criacao = await cliente.PostAsJsonAsync("/pessoas", entrada);
        Assert.Equal(HttpStatusCode.BadRequest, criacao.StatusCode);
        Assert.Equal("application/problem+json", criacao.Content.Headers.ContentType!.MediaType);
        var erro = await criacao.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(erro.GetProperty("errors").TryGetProperty(campo, out _));
        Assert.Empty((await cliente.GetFromJsonAsync<List<PessoaResumoResposta>>("/pessoas"))!);

        var pessoa = await CriarPessoaAsync(cliente);
        using var alteracao = await cliente.PutAsJsonAsync($"/pessoas/{pessoa.Id}", entrada);
        Assert.Equal(HttpStatusCode.BadRequest, alteracao.StatusCode);
        Assert.Equal(pessoa, await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{pessoa.Id}"));
    }

    [Fact]
    public async Task CriarEAlterarPessoa_DevemPersistirValoresSemEspacosNasExtremidades()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        using var criacao = await cliente.PostAsJsonAsync("/pessoas", new { nome = " Ana ", email = " ana@example.com " });
        Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);
        var cadastro = (await criacao.Content.ReadFromJsonAsync<CriarPessoaResposta>())!;
        var pessoa = (await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{cadastro.Id}"))!;
        Assert.Equal("Ana", pessoa.Nome);
        Assert.Equal("ana@example.com", pessoa.Email);

        using var alteracao = await cliente.PutAsJsonAsync($"/pessoas/{pessoa.Id}", new { nome = " Beatriz ", email = " beatriz@example.com " });
        Assert.Equal(HttpStatusCode.NoContent, alteracao.StatusCode);
        var pessoaSalva = (await cliente.GetFromJsonAsync<PessoaResposta>($"/pessoas/{pessoa.Id}"))!;
        Assert.Equal("Beatriz", pessoaSalva.Nome);
        Assert.Equal("beatriz@example.com", pessoaSalva.Email);
    }

    [Theory]
    [InlineData("", "ana@example.com")]
    [InlineData("Ana", "invalido")]
    public async Task DadoAntigoInvalido_NaoDeveSerConfundidoComErroDoClienteOuCorrigido(string nome, string email)
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        var id = Guid.NewGuid();
        using var escopo = aplicacao.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<PessoasDbContext>();
        await banco.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO Pessoas (Id, Nome, Email) VALUES ({id}, {nome}, {email})");

        using var resposta = await cliente.GetAsync($"/pessoas/{id}");

        Assert.Equal(HttpStatusCode.InternalServerError, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        var problema = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(500, problema.GetProperty("status").GetInt32());
        Assert.False(problema.TryGetProperty("exception", out _));
        var nomeArmazenado = await banco.Database.SqlQuery<string>($"SELECT Nome AS Value FROM Pessoas WHERE Id = {id}").SingleAsync();
        var emailArmazenado = await banco.Database.SqlQuery<string>($"SELECT Email AS Value FROM Pessoas WHERE Id = {id}").SingleAsync();
        Assert.Equal(nome, nomeArmazenado);
        Assert.Equal(email, emailArmazenado);
    }

    [Theory]
    [InlineData("not-json")]
    [InlineData("null")]
    public async Task CorpoInvalido_DeveSerRejeitadoPeloAspNet(string json)
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();

        using var resposta = await cliente.PostAsync("/pessoas", new StringContent(json, System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        Assert.Empty((await cliente.GetFromJsonAsync<List<PessoaResumoResposta>>("/pessoas"))!);
    }

    [Theory]
    [InlineData("/rota-inexistente")]
    [InlineData("/pessoas/id-invalido")]
    public async Task RotaInexistente_DeveUsarProblemDetails(string caminho)
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();

        using var resposta = await cliente.GetAsync(caminho);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        var problema = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(404, problema.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task ConteudoNaoJson_DeveRetornar415ComProblemDetails()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();

        using var resposta = await cliente.PostAsync("/pessoas", new StringContent("texto"));

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task ValorInvalido_ComAcceptTexto_DeveContinuarRetornandoErroDeValidacao()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CriarCliente();
        cliente.DefaultRequestHeaders.Accept.ParseAdd("text/plain");

        using var resposta = await cliente.PostAsJsonAsync("/pessoas", new { nome = "Ana", email = "invalido" });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        var problema = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(problema.GetProperty("errors").TryGetProperty("email", out _));
    }
}
