using ServiceRequests.Core.Interfaces;
using ServiceRequests.Core.Common.Events;
using ServiceRequests.Core.Aggregates.PessoaAggregate.Events;
using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;

namespace ServiceRequests.Core.Aggregates.PessoaAggregate;

public sealed class Pessoa : IAggregateRoot
{
    public Guid Id { get; private set; }
    public Nome? Nome { get; private set; }
    public Email? Email { get; private set; }

    private readonly List<IEventoDominio> eventos = [];
    public IReadOnlyCollection<IEventoDominio> Eventos => eventos.AsReadOnly();

    // A criação de uma nova pessoa passa pelo método Criar.
    // O EF Core também usa este construtor para recuperar registros existentes.
    private Pessoa() { }

    public static Pessoa Criar(Nome? nome, Email? email)
    {
        var pessoa = new Pessoa
        {
            Id = Guid.NewGuid(),
            Nome = nome,
            Email = email
        };

        pessoa.eventos.Add(new PessoaCriada(pessoa.Id, pessoa.Nome, pessoa.Email));
        return pessoa;
    }

    public bool AlterarNome(Nome? nome)
    {
        return AlterarDados(nome, Email);
    }

    public bool AlterarEmail(Email? email)
    {
        return AlterarDados(Nome, email);
    }

    public bool AlterarDados(Nome? nome, Email? email)
    {
        // Valores iguais não representam mudança de estado.
        if (Nome == nome && Email == email)
        {
            return false;
        }

        Nome = nome;
        Email = email;
        eventos.Add(new DadosPessoaAlterados(Id, Nome, Email));
        return true;
    }
}
