using Mediator;

namespace ServiceRequests.UseCases.Pessoas.Remover;

public sealed record RemoverPessoaCommand(Guid Id) : ICommand<bool>;
