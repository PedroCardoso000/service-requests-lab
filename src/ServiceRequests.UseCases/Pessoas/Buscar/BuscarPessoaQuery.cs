using Mediator;

namespace ServiceRequests.UseCases.Pessoas.Buscar;

public sealed record BuscarPessoaQuery(Guid Id) : IQuery<PessoaDto?>;
