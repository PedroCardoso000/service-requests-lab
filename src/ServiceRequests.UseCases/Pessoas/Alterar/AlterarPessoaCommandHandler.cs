using ServiceRequests.Core.Interfaces;
using Mediator;
using ServiceRequests.Core.Aggregates.PessoaAggregate;
using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;

namespace ServiceRequests.UseCases.Pessoas.Alterar;

public sealed class AlterarPessoaCommandHandler(IPessoaRepositorio repositorio)
    : ICommandHandler<AlterarPessoaCommand, bool>
{
    public async ValueTask<bool> Handle(AlterarPessoaCommand comando, CancellationToken cancelamento)
    {
        var pessoa = await repositorio.BuscarPorIdAsync(comando.Id, cancelamento);
        if (pessoa is null)
        {
            return false;
        }

        var nome = comando.Nome is null ? null : Nome.Criar(comando.Nome);
        var email = comando.Email is null ? null : Email.Criar(comando.Email);
        if (pessoa.AlterarDados(nome, email))
        {
            await repositorio.AtualizarAsync(pessoa, cancelamento);
        }

        return true;
    }
}
