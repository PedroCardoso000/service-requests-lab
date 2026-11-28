using Mediator;
using ServiceRequests.UseCases.Pessoas.Criar;

namespace ServiceRequests.Api.Configuracoes;

public static class ConfiguracaoMediator
{
    public static void ConfigurarMediator(this IServiceCollection servicos)
    {
        servicos.AddMediator(opcoes =>
        {
            opcoes.ServiceLifetime = ServiceLifetime.Scoped;
            opcoes.Assemblies = [typeof(CriarPessoaCommand)];
        });
    }
}
