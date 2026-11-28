using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Configuration;
using ServiceRequests.Infrastructure.Persistencia;

namespace ServiceRequests.IntegrationTests.Suporte;

public sealed class AplicacaoDeTeste(string ambiente = "Development", bool aplicarMigracoes = false) : WebApplicationFactory<Program>
{
    private readonly string caminhoBanco = Path.Combine(Path.GetTempPath(), $"pessoas-teste-{Guid.NewGuid():N}.db");
    protected override void ConfigureWebHost(IWebHostBuilder construtor)
    {
        construtor.UseEnvironment(ambiente);
        construtor.ConfigureAppConfiguration((_, configuracao) =>
            configuracao.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:Path"] = caminhoBanco,
                ["Database:ApplyMigrations"] = aplicarMigracoes.ToString()
            }));
        construtor.ConfigureServices(servicos =>
        {
            servicos.RemoveAll<DbContextOptions<PessoasDbContext>>();
            servicos.RemoveAll<Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration<PessoasDbContext>>();
            servicos.AddDbContext<PessoasDbContext>(opcoes => opcoes.UseSqlite($"Data Source={caminhoBanco};Pooling=False"));
        });
    }
    public HttpClient CriarCliente()
    {
        var cliente = CreateClient();
        using var escopo = Services.CreateScope();
        escopo.ServiceProvider.GetRequiredService<PessoasDbContext>().Database.Migrate();
        return cliente;
    }
    protected override void Dispose(bool liberarRecursos)
    {
        base.Dispose(liberarRecursos);
        if (!liberarRecursos) return;
        foreach (var sufixo in new[] { "", "-wal", "-shm" }) File.Delete(caminhoBanco + sufixo);
    }
}
