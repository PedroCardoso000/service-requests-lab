using ServiceRequests.Core.Interfaces;
using ServiceRequests.Core.Common.Exceptions;
using ServiceRequests.Core.Aggregates.PessoaAggregate;
using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;
using ServiceRequests.UseCases.Pessoas.Alterar;
using ServiceRequests.UseCases.Pessoas.Buscar;
using ServiceRequests.UseCases.Pessoas.Criar;
using ServiceRequests.UseCases.Pessoas.Listar;
using ServiceRequests.UseCases.Pessoas.Remover;

namespace ServiceRequests.UnitTests.UseCases;

public class PessoaHandlersTests
{
    [Fact]
    public async Task CriarPessoa_ComEmailInvalido_NaoDeveChamarRepositorio()
    {
        var repositorio = new RepositorioDeTeste();
        var handler = new CriarPessoaCommandHandler(repositorio);

        await Assert.ThrowsAsync<ValorInvalidoException>(() =>
            handler.Handle(new CriarPessoaCommand("Ana", "invalido"), CancellationToken.None).AsTask());

        Assert.Null(repositorio.PessoaAdicionada);
    }

    [Fact]
    public async Task AlterarPessoa_ComEmailInvalido_DevePreservarEstadoEEventos()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));
        var repositorio = new RepositorioDeTeste { PessoaEncontrada = pessoa };
        var handler = new AlterarPessoaCommandHandler(repositorio);

        await Assert.ThrowsAsync<ValorInvalidoException>(() =>
            handler.Handle(new AlterarPessoaCommand(pessoa.Id, "Beatriz", "invalido"), CancellationToken.None).AsTask());

        Assert.Equal("Ana", pessoa.Nome!.Valor);
        Assert.Equal("ana@example.com", pessoa.Email!.Valor);
        Assert.Single(pessoa.Eventos);
        Assert.Null(repositorio.PessoaAtualizada);
    }

    [Theory]
    [InlineData("Ana", "ana@example.com")]
    [InlineData(" Ana ", " ana@example.com ")]
    public async Task AlterarPessoa_ComValoresEquivalentes_NaoDeveGravar(string nome, string email)
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));
        var repositorio = new RepositorioDeTeste { PessoaEncontrada = pessoa };
        var handler = new AlterarPessoaCommandHandler(repositorio);

        var encontrou = await handler.Handle(new AlterarPessoaCommand(pessoa.Id, nome, email), CancellationToken.None);

        Assert.True(encontrou);
        Assert.Null(repositorio.PessoaAtualizada);
        Assert.Single(pessoa.Eventos);
    }

    [Fact]
    public async Task CriarPessoa_DeveGravarEDevolverSomenteId()
    {
        // O handler pode ser testado diretamente, sem Mediator, HTTP ou SQLite.
        var repositorio = new RepositorioDeTeste();
        var handler = new CriarPessoaCommandHandler(repositorio);

        var id = await handler.Handle(new CriarPessoaCommand("Ana", "ana@example.com"), CancellationToken.None);

        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal(id, repositorio.PessoaAdicionada!.Id);
        Assert.Equal("Ana", repositorio.PessoaAdicionada.Nome!.Valor);
        Assert.Equal("ana@example.com", repositorio.PessoaAdicionada.Email!.Valor);
    }

    [Fact]
    public async Task AlterarPessoa_DeveUsarAgregadoESolicitarGravacao()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));
        var repositorio = new RepositorioDeTeste { PessoaEncontrada = pessoa };
        var handler = new AlterarPessoaCommandHandler(repositorio);

        var encontrou = await handler.Handle(new AlterarPessoaCommand(pessoa.Id, "Beatriz", "beatriz@example.com"), CancellationToken.None);

        Assert.True(encontrou);
        Assert.Equal("Beatriz", pessoa.Nome!.Valor);
        Assert.Equal("beatriz@example.com", pessoa.Email!.Valor);
        Assert.Same(pessoa, repositorio.PessoaAtualizada);
    }

    [Fact]
    public async Task RemoverPessoa_DeveSolicitarRemocaoDoCadastroEncontrado()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));
        var repositorio = new RepositorioDeTeste { PessoaEncontrada = pessoa };
        var handler = new RemoverPessoaCommandHandler(repositorio);

        var removeu = await handler.Handle(new RemoverPessoaCommand(pessoa.Id), CancellationToken.None);

        Assert.True(removeu);
        Assert.Same(pessoa, repositorio.PessoaRemovida);
    }

    [Fact]
    public async Task PessoaInexistente_NaoDeveSolicitarAtualizacaoOuRemocao()
    {
        var repositorio = new RepositorioDeTeste();
        var id = Guid.NewGuid();

        var alterou = await new AlterarPessoaCommandHandler(repositorio)
            .Handle(new AlterarPessoaCommand(id, "Ana", "ana@example.com"), CancellationToken.None);
        var removeu = await new RemoverPessoaCommandHandler(repositorio)
            .Handle(new RemoverPessoaCommand(id), CancellationToken.None);

        Assert.False(alterou);
        Assert.False(removeu);
        Assert.Null(repositorio.PessoaAtualizada);
        Assert.Null(repositorio.PessoaRemovida);
    }

    [Fact]
    public async Task BuscarEListarPessoas_DevemDevolverDtosSemExporAgregado()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));
        var repositorio = new RepositorioDeTeste { PessoaEncontrada = pessoa };
        var buscar = new BuscarPessoaQueryHandler(repositorio);
        var listar = new ListarPessoasQueryHandler(repositorio);

        var detalhe = await buscar.Handle(new BuscarPessoaQuery(pessoa.Id), CancellationToken.None);
        var resumos = await listar.Handle(new ListarPessoasQuery(), CancellationToken.None);

        Assert.Equal(pessoa.Id, detalhe!.Id);
        Assert.Equal("Ana", detalhe.Nome);
        Assert.Equal("ana@example.com", detalhe.Email);
        var resumo = Assert.Single(resumos);
        Assert.Equal(pessoa.Id, resumo.Id);
        Assert.Equal("Ana", resumo.Nome);
        Assert.Null(await buscar.Handle(new BuscarPessoaQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task ListarPessoaSemNome_DevePreservarNomeNuloNoResumo()
    {
        var pessoa = Pessoa.Criar(null, Email.Criar("ana@example.com"));
        var repositorio = new RepositorioDeTeste { PessoaEncontrada = pessoa };
        var handler = new ListarPessoasQueryHandler(repositorio);

        var resumos = await handler.Handle(new ListarPessoasQuery(), CancellationToken.None);

        var resumo = Assert.Single(resumos);
        Assert.Equal(pessoa.Id, resumo.Id);
        Assert.Null(resumo.Nome);
    }

    // Fornece resultados controlados e registra solicitações; não simula um banco completo.
    private sealed class RepositorioDeTeste : IPessoaRepositorio
    {
        public Pessoa? PessoaEncontrada { get; init; }
        public Pessoa? PessoaAdicionada { get; private set; }
        public Pessoa? PessoaAtualizada { get; private set; }
        public Pessoa? PessoaRemovida { get; private set; }

        public Task AdicionarAsync(Pessoa pessoa, CancellationToken cancelamento)
        {
            cancelamento.ThrowIfCancellationRequested();
            PessoaAdicionada = pessoa;
            return Task.CompletedTask;
        }

        public Task<Pessoa?> BuscarPorIdAsync(Guid id, CancellationToken cancelamento)
        {
            cancelamento.ThrowIfCancellationRequested();
            return Task.FromResult(PessoaEncontrada?.Id == id ? PessoaEncontrada : null);
        }

        public Task<List<Pessoa>> ListarAsync(CancellationToken cancelamento)
        {
            cancelamento.ThrowIfCancellationRequested();
            List<Pessoa> pessoas = PessoaEncontrada is null ? [] : [PessoaEncontrada];
            return Task.FromResult(pessoas);
        }

        public Task AtualizarAsync(Pessoa pessoa, CancellationToken cancelamento)
        {
            cancelamento.ThrowIfCancellationRequested();
            PessoaAtualizada = pessoa;
            return Task.CompletedTask;
        }

        public Task RemoverAsync(Pessoa pessoa, CancellationToken cancelamento)
        {
            cancelamento.ThrowIfCancellationRequested();
            PessoaRemovida = pessoa;
            return Task.CompletedTask;
        }
    }
}
