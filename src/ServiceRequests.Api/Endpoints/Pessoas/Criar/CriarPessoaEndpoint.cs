namespace ServiceRequests.Api.Endpoints.Pessoas.Criar;

public static class CriarPessoaEndpoint
{
    public static void Mapear(RouteGroupBuilder grupo)
    {
        grupo.MapPost("/", CriarPessoaHandler.CriarPessoaAsync)
            .WithName("CriarPessoa")
            .WithSummary("Cria uma pessoa.")
            .Accepts<CriarPessoaRequest>("application/json")
            .Produces<CriarPessoaResposta>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status415UnsupportedMediaType);
    }
}
