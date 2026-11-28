using ServiceRequests.Core.Interfaces;
using Mediator;
using ServiceRequests.Core.Aggregates.PessoaAggregate;

namespace ServiceRequests.UseCases.Pessoas.Buscar;

public sealed class BuscarPessoaQueryHandler(IPessoaRepositorio repositorio)
    : IQueryHandler<BuscarPessoaQuery, PessoaDto?>
{
    public async ValueTask<PessoaDto?> Handle(BuscarPessoaQuery consulta, CancellationToken cancelamento)
    {
        var pessoa = await repositorio.BuscarPorIdAsync(consulta.Id, cancelamento);
        if (pessoa is null)
        {
            return null;
        }

        return new PessoaDto(pessoa.Id, pessoa.Nome?.Valor, pessoa.Email?.Valor);
    }
}
