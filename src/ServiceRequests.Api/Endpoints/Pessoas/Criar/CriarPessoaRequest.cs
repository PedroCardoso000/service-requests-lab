using System.Text.Json.Serialization;

namespace ServiceRequests.Api.Endpoints.Pessoas.Criar;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CriarPessoaRequest(string? Nome, string? Email);
