using ServiceRequests.Api.Erros;

namespace ServiceRequests.Api.Configuracoes;

public static class ConfiguracaoHttp
{
    public static void ConfigurarHttp(this IServiceCollection servicos)
    {
        servicos.AddProblemDetails();
        servicos.AddExceptionHandler<TratamentoExcecoes>();
        servicos.Configure<RouteHandlerOptions>(opcoes => opcoes.ThrowOnBadRequest = false);
    }
}
