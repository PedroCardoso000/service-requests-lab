namespace ServiceRequests.Api.Endpoints.Pessoas.Buscar;

public static class BuscarPessoaEndpoint
{
    public static void Mapear(RouteGroupBuilder grupo)
    {
        grupo.MapGet("/{id:guid}", BuscarPessoaHandler.BuscarPessoaAsync)
            .WithName("BuscarPessoa")
            .WithSummary("Busca uma pessoa pelo ID.")
            .Produces<PessoaResposta>()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
