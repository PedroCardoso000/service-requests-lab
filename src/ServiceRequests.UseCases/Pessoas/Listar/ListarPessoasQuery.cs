using Mediator;

namespace ServiceRequests.UseCases.Pessoas.Listar;

public sealed record ListarPessoasQuery : IQuery<List<PessoaResumoDto>>;
