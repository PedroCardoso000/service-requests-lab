using Microsoft.AspNetCore.Diagnostics;
using ServiceRequests.Core.Common.Exceptions;

namespace ServiceRequests.Api.Erros;

// Traduz a rejeição do domínio na borda HTTP. Falhas inesperadas seguem como 500.
public sealed class TratamentoExcecoes : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto, Exception excecao, CancellationToken cancelamento)
    {
        if (excecao is not ValorInvalidoException erro)
        {
            return false;
        }

        var erros = new Dictionary<string, string[]>
        {
            [erro.Campo] = [erro.Message]
        };

        await Results.ValidationProblem(
            erros,
            title: "Um ou mais valores são inválidos.",
            instance: contexto.Request.Path).ExecuteAsync(contexto);
        return true;
    }
}
