using ServiceRequests.Core.Aggregates.PessoaAggregate;

namespace ServiceRequests.Core.Interfaces;

// Contrato de persistência do agregado Pessoa, sem conhecer o banco utilizado.
public interface IPessoaRepositorio
{
    // Cada operação de gravação persiste os dados antes de terminar.
    Task AdicionarAsync(Pessoa pessoa, CancellationToken cancelamento);
    // ID inexistente retorna null; listagem sem registros retorna uma lista vazia.
    Task<Pessoa?> BuscarPorIdAsync(Guid id, CancellationToken cancelamento);
    Task<List<Pessoa>> ListarAsync(CancellationToken cancelamento);
    Task AtualizarAsync(Pessoa pessoa, CancellationToken cancelamento);
    Task RemoverAsync(Pessoa pessoa, CancellationToken cancelamento);
}
