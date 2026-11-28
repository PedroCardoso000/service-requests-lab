using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;
using ServiceRequests.Core.Aggregates.PessoaAggregate;
using ServiceRequests.Core.Aggregates.PessoaAggregate.Events;

namespace ServiceRequests.UnitTests.Core;

public class PessoaTests
{
    [Fact]
    public void CriarPessoa_DeveGerarIdEGuardarDadosInformados()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));

        Assert.NotEqual(Guid.Empty, pessoa.Id);
        Assert.Equal("Ana", pessoa.Nome!.Valor);
        Assert.Equal("ana@example.com", pessoa.Email!.Valor);
        var evento = Assert.IsType<PessoaCriada>(Assert.Single(pessoa.Eventos));
        Assert.Equal(pessoa.Id, evento.PessoaId);
        Assert.Equal(pessoa.Nome, evento.Nome);
        Assert.Equal(pessoa.Email, evento.Email);
    }

    [Fact]
    public void AlterarDados_DeveSubstituirNomeEmailEPreservarId()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));
        var idOriginal = pessoa.Id;

        var alterou = pessoa.AlterarDados(Nome.Criar("Beatriz"), Email.Criar("beatriz@example.com"));

        Assert.True(alterou);
        Assert.Equal(idOriginal, pessoa.Id);
        Assert.Equal("Beatriz", pessoa.Nome!.Valor);
        Assert.Equal("beatriz@example.com", pessoa.Email!.Valor);
        var evento = Assert.Single(pessoa.Eventos.OfType<DadosPessoaAlterados>());
        Assert.Equal(pessoa.Id, evento.PessoaId);
        Assert.Equal(pessoa.Nome, evento.Nome);
        Assert.Equal(pessoa.Email, evento.Email);
        var criacao = Assert.Single(pessoa.Eventos.OfType<PessoaCriada>());
        Assert.Equal("Ana", criacao.Nome!.Valor);
        Assert.Equal("ana@example.com", criacao.Email!.Valor);
    }

    [Fact]
    public void AlterarDados_ComValoresIguais_NaoDeveRegistrarAlteracao()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));

        // Outras instâncias com os mesmos valores representam os mesmos dados.
        var alterou = pessoa.AlterarDados(Nome.Criar("Ana"), Email.Criar("ana@example.com"));

        Assert.False(alterou);
        Assert.IsType<PessoaCriada>(Assert.Single(pessoa.Eventos));
    }

    [Fact]
    public void AlterarNome_DevePreservarEmailERegistrarUmaAlteracao()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));

        var alterou = pessoa.AlterarNome(Nome.Criar("Beatriz"));

        Assert.True(alterou);
        Assert.Equal(Nome.Criar("Beatriz"), pessoa.Nome);
        Assert.Equal(Email.Criar("ana@example.com"), pessoa.Email);
        Assert.Single(pessoa.Eventos.OfType<DadosPessoaAlterados>());
    }

    [Fact]
    public void AlterarEmail_DevePreservarNomeERegistrarUmaAlteracao()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));

        var alterou = pessoa.AlterarEmail(Email.Criar("outro@example.com"));

        Assert.True(alterou);
        Assert.Equal(Nome.Criar("Ana"), pessoa.Nome);
        Assert.Equal(Email.Criar("outro@example.com"), pessoa.Email);
        Assert.Single(pessoa.Eventos.OfType<DadosPessoaAlterados>());
    }

    [Fact]
    public void AlterarDados_ParaAusentes_DeveRegistrarMudancaSomenteUmaVez()
    {
        var pessoa = Pessoa.Criar(Nome.Criar("Ana"), Email.Criar("ana@example.com"));

        Assert.True(pessoa.AlterarDados(null, null));
        Assert.False(pessoa.AlterarDados(null, null));

        Assert.Null(pessoa.Nome);
        Assert.Null(pessoa.Email);
        var evento = Assert.Single(pessoa.Eventos.OfType<DadosPessoaAlterados>());
        Assert.Null(evento.Nome);
        Assert.Null(evento.Email);
    }

    [Fact]
    public void CriarPessoa_SemNomeEEmail_DevePreservarAusenciaDosValores()
    {
        var pessoa = Pessoa.Criar(null, null);

        Assert.Null(pessoa.Nome);
        Assert.Null(pessoa.Email);
        Assert.False(pessoa.AlterarDados(null, null));
        Assert.IsType<PessoaCriada>(Assert.Single(pessoa.Eventos));
    }
}
