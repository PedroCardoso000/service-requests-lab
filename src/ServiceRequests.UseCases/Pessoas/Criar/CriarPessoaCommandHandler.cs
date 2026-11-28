using ServiceRequests.Core.Interfaces;
using Mediator;
using ServiceRequests.Core.Aggregates.PessoaAggregate;
using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;

namespace ServiceRequests.UseCases.Pessoas.Criar;

public sealed class CriarPessoaCommandHandler(IPessoaRepositorio repositorio)
    : ICommandHandler<CriarPessoaCommand, Guid>
{
    public async ValueTask<Guid> Handle(CriarPessoaCommand comando, CancellationToken cancelamento)
    {
        var nome = comando.Nome is null ? null : Nome.Criar(comando.Nome);
        var email = comando.Email is null ? null : Email.Criar(comando.Email);
        var pessoa = Pessoa.Criar(nome, email);

        await repositorio.AdicionarAsync(pessoa, cancelamento);
        return pessoa.Id;
    }
}
