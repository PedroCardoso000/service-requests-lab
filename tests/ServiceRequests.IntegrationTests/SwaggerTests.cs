using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ServiceRequests.IntegrationTests.Suporte;

namespace ServiceRequests.IntegrationTests;

public class SwaggerTests
{
    [Fact]
    public async Task Documentacao_DeveDescreverTodasAsOperacoesDePessoa()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CreateClient();

        var documento = await cliente.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        var caminhos = documento.GetProperty("paths").EnumerateObject()
            .ToDictionary(caminho => caminho.Name.TrimEnd('/'), caminho => caminho.Value);

        Assert.Equal("Cadastro de Pessoa", documento.GetProperty("info").GetProperty("title").GetString());
        Assert.True(caminhos["/pessoas"].TryGetProperty("post", out _));
        Assert.True(caminhos["/pessoas"].TryGetProperty("get", out _));
        Assert.True(caminhos["/pessoas/{id}"].TryGetProperty("get", out _));
        Assert.True(caminhos["/pessoas/{id}"].TryGetProperty("put", out _));
        Assert.True(caminhos["/pessoas/{id}"].TryGetProperty("delete", out _));
    }

    [Fact]
    public async Task PaginaSwagger_DeveCarregarInterfaceEConfiguracao()
    {
        using var aplicacao = new AplicacaoDeTeste();
        using var cliente = aplicacao.CreateClient();

        using var resposta = await cliente.GetAsync("/swagger");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("text/html", resposta.Content.Headers.ContentType!.MediaType);
        Assert.Contains("swagger-ui", await resposta.Content.ReadAsStringAsync());

        var inicializacao = await cliente.GetStringAsync("/swagger/index.js");
        Assert.Contains("v1/swagger.json", inicializacao);
        using var script = await cliente.GetAsync("/swagger/swagger-ui-bundle.js");
        Assert.Equal(HttpStatusCode.OK, script.StatusCode);
    }

    [Theory]
    [InlineData("/swagger/index.html")]
    [InlineData("/swagger/v1/swagger.json")]
    public async Task Swagger_EmProducao_DevePermanecerDesabilitado(string caminho)
    {
        using var aplicacao = new AplicacaoDeTeste("Production");
        using var cliente = aplicacao.CreateClient();

        using var resposta = await cliente.GetAsync(caminho);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
