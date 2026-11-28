namespace ServiceRequests.Api.Endpoints.Pessoas.Listar;

public static class ListarPessoasEndpoint
{
    public static void Mapear(RouteGroupBuilder grupo)
    {
        grupo.MapGet("/", ListarPessoasHandler.ListarPessoasAsync)
            .WithName("ListarPessoas")
            .WithSummary("Lista as pessoas cadastradas.")
            .Produces<List<PessoaResumoResposta>>();
    }
}
