using ServiceRequests.Core.Common.Events;
using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;

namespace ServiceRequests.Core.Aggregates.PessoaAggregate.Events;

public sealed record DadosPessoaAlterados(Guid PessoaId, Nome? Nome, Email? Email) : IEventoDominio;
