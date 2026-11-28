using Mediator;
using ServiceRequests.UseCases.Pessoas.Criar;

namespace ServiceRequests.Api.Endpoints.Pessoas.Criar;

internal static class CriarPessoaHandler
{
    internal static async Task<IResult> CriarPessoaAsync(
        CriarPessoaRequest entrada, IMediator mediator, CancellationToken cancelamento)
    {
        var comando = new CriarPessoaCommand(entrada.Nome, entrada.Email);
        var id = await mediator.Send(comando, cancelamento);
        return Results.Created($"/pessoas/{id}", new CriarPessoaResposta(id));
    }
}
