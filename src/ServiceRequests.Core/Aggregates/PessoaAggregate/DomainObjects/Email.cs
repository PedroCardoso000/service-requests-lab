using System.Net.Mail;
using ServiceRequests.Core.Common.Exceptions;

namespace ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;

public sealed record Email
{
    public string Valor { get; }

    private Email(string valor)
    {
        Valor = valor;
    }

    public static Email Criar(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ValorInvalidoException("email", "O e-mail não pode ser vazio ou conter apenas espaços.");
        }

        var email = valor.Trim();
        // Aceita somente um endereço, sem nome de exibição ou quebras de linha.
        if (email.Contains('\r') || email.Contains('\n')
            || !MailAddress.TryCreate(email, out var endereco)
            || !string.Equals(endereco.Address, email, StringComparison.Ordinal))
        {
            throw new ValorInvalidoException("email", "Informe um endereço de e-mail válido.");
        }

        return new Email(email);
    }
}
