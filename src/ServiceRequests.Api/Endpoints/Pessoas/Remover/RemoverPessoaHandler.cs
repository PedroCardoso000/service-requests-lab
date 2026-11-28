using Mediator;
using ServiceRequests.UseCases.Pessoas.Remover;

namespace ServiceRequests.Api.Endpoints.Pessoas.Remover;

internal static class RemoverPessoaHandler
{
    internal static async Task<IResult> RemoverPessoaAsync(
        Guid id, IMediator mediator, CancellationToken cancelamento)
    {
        var removeu = await mediator.Send(new RemoverPessoaCommand(id), cancelamento);
        if (!removeu)
        {
            return Results.Problem(statusCode: 404, title: "Pessoa não encontrada.");
        }

        return Results.NoContent();
    }
}
