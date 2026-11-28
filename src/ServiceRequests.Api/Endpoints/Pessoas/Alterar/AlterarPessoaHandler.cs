using Mediator;
using ServiceRequests.UseCases.Pessoas.Alterar;

namespace ServiceRequests.Api.Endpoints.Pessoas.Alterar;

internal static class AlterarPessoaHandler
{
    internal static async Task<IResult> AlterarPessoaAsync(
        Guid id, AlterarPessoaRequest entrada, IMediator mediator, CancellationToken cancelamento)
    {
        var comando = new AlterarPessoaCommand(id, entrada.Nome, entrada.Email);
        var encontrou = await mediator.Send(comando, cancelamento);
        if (!encontrou)
        {
            return Results.Problem(statusCode: 404, title: "Pessoa não encontrada.");
        }

        return Results.NoContent();
    }
}
