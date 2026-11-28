using ServiceRequests.Core.Interfaces;
using Mediator;
using ServiceRequests.Core.Aggregates.PessoaAggregate;

namespace ServiceRequests.UseCases.Pessoas.Listar;

public sealed class ListarPessoasQueryHandler(IPessoaRepositorio repositorio)
    : IQueryHandler<ListarPessoasQuery, List<PessoaResumoDto>>
{
    public async ValueTask<List<PessoaResumoDto>> Handle(ListarPessoasQuery consulta, CancellationToken cancelamento)
    {
        var pessoas = await repositorio.ListarAsync(cancelamento);
        return pessoas.Select(pessoa => new PessoaResumoDto(pessoa.Id, pessoa.Nome?.Valor)).ToList();
    }
}
