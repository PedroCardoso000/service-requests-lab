namespace ServiceRequests.Api.Endpoints.Pessoas.Alterar;

public static class AlterarPessoaEndpoint
{
    public static void Mapear(RouteGroupBuilder grupo)
    {
        grupo.MapPut("/{id:guid}", AlterarPessoaHandler.AlterarPessoaAsync)
            .WithName("AlterarPessoa")
            .WithSummary("Altera nome e e-mail de uma pessoa.")
            .Accepts<AlterarPessoaRequest>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status415UnsupportedMediaType);
    }
}
