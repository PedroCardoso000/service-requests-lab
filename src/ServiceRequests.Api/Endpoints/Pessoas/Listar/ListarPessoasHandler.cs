using Mediator;
using ServiceRequests.UseCases.Pessoas.Listar;

namespace ServiceRequests.Api.Endpoints.Pessoas.Listar;

internal static class ListarPessoasHandler
{
    internal static async Task<IResult> ListarPessoasAsync(
        IMediator mediator, CancellationToken cancelamento)
    {
        var pessoas = await mediator.Send(new ListarPessoasQuery(), cancelamento);
        return Results.Ok(pessoas.Select(pessoa => pessoa.ParaResposta()).ToList());
    }
}
