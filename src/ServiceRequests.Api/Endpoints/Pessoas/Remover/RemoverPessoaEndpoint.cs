namespace ServiceRequests.Api.Endpoints.Pessoas.Remover;

public static class RemoverPessoaEndpoint
{
    public static void Mapear(RouteGroupBuilder grupo)
    {
        grupo.MapDelete("/{id:guid}", RemoverPessoaHandler.RemoverPessoaAsync)
            .WithName("RemoverPessoa")
            .WithSummary("Remove uma pessoa pelo ID.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
