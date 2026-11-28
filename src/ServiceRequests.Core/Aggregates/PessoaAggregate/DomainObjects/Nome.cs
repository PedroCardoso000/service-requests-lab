using ServiceRequests.Core.Common.Exceptions;

namespace ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;

public sealed record Nome
{
    public string Valor { get; }

    private Nome(string valor)
    {
        Valor = valor;
    }

    public static Nome Criar(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ValorInvalidoException("nome", "O nome não pode ser vazio ou conter apenas espaços.");
        }

        return new Nome(valor.Trim());
    }
}
