namespace ServiceRequests.Core.Common.Exceptions;

public sealed class ValorInvalidoException(string campo, string mensagem) : Exception(mensagem)
{
    public string Campo { get; } = campo;
}
