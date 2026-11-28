using Mediator;

namespace ServiceRequests.UseCases.Pessoas.Criar;

public sealed record CriarPessoaCommand(string? Nome, string? Email) : ICommand<Guid>;
