using ServiceRequests.Api.Endpoints.Pessoas.Alterar;
using ServiceRequests.Api.Endpoints.Pessoas.Buscar;
using ServiceRequests.Api.Endpoints.Pessoas.Criar;
using ServiceRequests.Api.Endpoints.Pessoas.Listar;
using ServiceRequests.Api.Endpoints.Pessoas.Remover;

namespace ServiceRequests.Api.Endpoints;

public static class MapeamentoEndpoints
{
    public static void MapearEndpoints(this WebApplication aplicacao)
    {
        var pessoas = aplicacao.MapGroup("/pessoas").WithTags("Pessoas");

        CriarPessoaEndpoint.Mapear(pessoas);
        BuscarPessoaEndpoint.Mapear(pessoas);
        ListarPessoasEndpoint.Mapear(pessoas);
        AlterarPessoaEndpoint.Mapear(pessoas);
        RemoverPessoaEndpoint.Mapear(pessoas);
    }
}
