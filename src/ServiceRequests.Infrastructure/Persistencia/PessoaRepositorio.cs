using ServiceRequests.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

using ServiceRequests.Core.Aggregates.PessoaAggregate;

namespace ServiceRequests.Infrastructure.Persistencia;

// Implementa o contrato da aplicação usando EF Core. Cada gravação já salva no banco.
public sealed class PessoaRepositorio(PessoasDbContext banco) : IPessoaRepositorio
{
    public async Task AdicionarAsync(Pessoa pessoa, CancellationToken cancelamento)
    {
        banco.Pessoas.Add(pessoa);
        await banco.SaveChangesAsync(cancelamento);
    }

    public async Task<Pessoa?> BuscarPorIdAsync(Guid id, CancellationToken cancelamento)
    {
        return await banco.Pessoas.AsNoTracking()
            .SingleOrDefaultAsync(pessoa => pessoa.Id == id, cancelamento);
    }

    public async Task<List<Pessoa>> ListarAsync(CancellationToken cancelamento)
    {
        return await banco.Pessoas.AsNoTracking()
            .OrderBy(pessoa => pessoa.Nome)
            .ThenBy(pessoa => pessoa.Id)
            .ToListAsync(cancelamento);
    }

    public async Task AtualizarAsync(Pessoa pessoa, CancellationToken cancelamento)
    {
        banco.Pessoas.Update(pessoa);
        await banco.SaveChangesAsync(cancelamento);
    }

    public async Task RemoverAsync(Pessoa pessoa, CancellationToken cancelamento)
    {
        banco.Pessoas.Remove(pessoa);
        await banco.SaveChangesAsync(cancelamento);
    }
}
