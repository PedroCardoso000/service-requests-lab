using ServiceRequests.Core.Interfaces;
using Mediator;
using ServiceRequests.Core.Aggregates.PessoaAggregate;

namespace ServiceRequests.UseCases.Pessoas.Remover;

public sealed class RemoverPessoaCommandHandler(IPessoaRepositorio repositorio)
    : ICommandHandler<RemoverPessoaCommand, bool>
{
    public async ValueTask<bool> Handle(RemoverPessoaCommand comando, CancellationToken cancelamento)
    {
        var pessoa = await repositorio.BuscarPorIdAsync(comando.Id, cancelamento);
        if (pessoa is null)
        {
            return false;
        }

        await repositorio.RemoverAsync(pessoa, cancelamento);
        return true;
    }
}
