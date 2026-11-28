using Mediator;
using ServiceRequests.UseCases.Pessoas.Buscar;

namespace ServiceRequests.Api.Endpoints.Pessoas.Buscar;

internal static class BuscarPessoaHandler
{
    internal static async Task<IResult> BuscarPessoaAsync(
        Guid id, IMediator mediator, CancellationToken cancelamento)
    {
        var pessoa = await mediator.Send(new BuscarPessoaQuery(id), cancelamento);
        if (pessoa is null)
        {
            return Results.Problem(statusCode: 404, title: "Pessoa não encontrada.");
        }

        return Results.Ok(pessoa.ParaResposta());
    }
}
