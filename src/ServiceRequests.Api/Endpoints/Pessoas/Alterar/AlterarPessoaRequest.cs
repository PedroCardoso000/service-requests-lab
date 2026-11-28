using System.Text.Json.Serialization;

namespace ServiceRequests.Api.Endpoints.Pessoas.Alterar;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AlterarPessoaRequest(string? Nome, string? Email);
