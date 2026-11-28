using Mediator;

namespace ServiceRequests.UseCases.Pessoas.Alterar;

public sealed record AlterarPessoaCommand(Guid Id, string? Nome, string? Email) : ICommand<bool>;
