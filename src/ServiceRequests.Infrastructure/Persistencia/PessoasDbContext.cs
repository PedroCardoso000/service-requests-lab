using Microsoft.EntityFrameworkCore;
using ServiceRequests.Core.Aggregates.PessoaAggregate;
using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;
using ServiceRequests.Core.Common.Exceptions;

namespace ServiceRequests.Infrastructure.Persistencia;

public sealed class PessoasDbContext(DbContextOptions<PessoasDbContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var pessoa = modelBuilder.Entity<Pessoa>();
        // O banco continua armazenando texto nas mesmas colunas. EF não passa
        // valores nulos pelos conversores: eles permanecem nulos na entidade.
        pessoa.Property(pessoa => pessoa.Nome)
            .HasConversion(nome => nome!.Valor, valor => RestaurarNome(valor))
            .IsRequired(false);
        pessoa.Property(pessoa => pessoa.Email)
            .HasConversion(email => email!.Valor, valor => RestaurarEmail(valor))
            .IsRequired(false);

        // Registrar um fato em memória não significa gravá-lo ou publicá-lo.
        pessoa.Ignore(pessoa => pessoa.Eventos);
    }

    // Um dado inválido armazenado é um problema do banco, não da requisição atual.
    private static Nome RestaurarNome(string valor)
    {
        try
        {
            return Nome.Criar(valor);
        }
        catch (ValorInvalidoException erro)
        {
            throw new InvalidDataException("O banco contém um nome inválido. Revise o cadastro existente.", erro);
        }
    }

    private static Email RestaurarEmail(string valor)
    {
        try
        {
            return Email.Criar(valor);
        }
        catch (ValorInvalidoException erro)
        {
            throw new InvalidDataException("O banco contém um e-mail inválido. Revise o cadastro existente.", erro);
        }
    }
}
