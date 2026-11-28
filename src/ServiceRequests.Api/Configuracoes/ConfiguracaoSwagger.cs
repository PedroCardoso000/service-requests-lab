namespace ServiceRequests.Api.Configuracoes;

public static class ConfiguracaoSwagger
{
    public static void ConfigurarSwagger(this IServiceCollection servicos)
    {
        servicos.AddEndpointsApiExplorer();
        servicos.AddSwaggerGen(opcoes =>
        {
            opcoes.SwaggerDoc("v1", new()
            {
                Title = "Cadastro de Pessoa",
                Version = "v1",
                Description = "API para criar, buscar, listar, alterar e remover pessoas."
            });
        });
    }

    public static void UsarSwagger(this WebApplication aplicacao)
    {
        if (!aplicacao.Environment.IsDevelopment())
        {
            return;
        }

        aplicacao.UseSwagger();
        aplicacao.UseSwaggerUI(opcoes =>
        {
            opcoes.SwaggerEndpoint("v1/swagger.json", "Cadastro de Pessoa");
            opcoes.DocumentTitle = "Cadastro de Pessoa — Swagger";
        });
    }
}
