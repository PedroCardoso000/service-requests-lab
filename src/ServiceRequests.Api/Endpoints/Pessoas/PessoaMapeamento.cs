using ServiceRequests.UseCases.Pessoas;
using ServiceRequests.Api.Endpoints.Pessoas.Listar;

namespace ServiceRequests.Api.Endpoints.Pessoas;

internal static class PessoaMapeamento
{
    internal static PessoaResposta ParaResposta(this PessoaDto pessoa)
    {
        return new PessoaResposta(pessoa.Id, pessoa.Nome, pessoa.Email);
    }

    internal static PessoaResumoResposta ParaResposta(this PessoaResumoDto pessoa)
    {
        return new PessoaResumoResposta(pessoa.Id, pessoa.Nome);
    }
}
