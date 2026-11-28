using ServiceRequests.Core.Common.Exceptions;
using ServiceRequests.Core.Aggregates.PessoaAggregate.DomainObjects;

namespace ServiceRequests.UnitTests.Core;

public class ObjetosDeValorTests
{
    [Fact]
    public void Nome_Criar_DeveRemoverEspacosECompararPorValor()
    {
        var nome = Nome.Criar("  Ana  ");
        var outroNome = Nome.Criar("Beatriz");

        Assert.Equal("Ana", nome.Valor);
        Assert.Equal(Nome.Criar("Ana"), nome);
        Assert.NotSame(Nome.Criar("Ana"), nome);
        Assert.NotEqual(nome, outroNome);
        Assert.Equal("Ana", nome.Valor);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("\t\r\n")]
    public void Nome_Criar_ComValorInvalido_DeveRejeitar(string? valor)
    {
        var erro = Assert.Throws<ValorInvalidoException>(() => Nome.Criar(valor));

        Assert.Equal("nome", erro.Campo);
    }

    [Theory]
    [InlineData("Ana")]
    [InlineData("João da Silva")]
    [InlineData("Anne-Marie")]
    public void Nome_Criar_NaoDeveExigirSobrenomeOuRestringirAcentos(string valor)
    {
        Assert.Equal(valor, Nome.Criar(valor).Valor);
    }

    [Fact]
    public void Email_Criar_DeveRemoverEspacosEPreservarGrafia()
    {
        var email = Email.Criar("  Ana@Example.COM  ");

        Assert.Equal("Ana@Example.COM", email.Valor);
        Assert.Equal(Email.Criar("Ana@Example.COM"), email);
        Assert.NotEqual(email, Email.Criar("outra@example.com"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("ana")]
    [InlineData("ana@")]
    [InlineData("@example.com")]
    [InlineData("ana@@example.com")]
    [InlineData("Ana <ana@example.com>")]
    [InlineData("ana@example.com,outra@example.com")]
    [InlineData("ana\r\n@example.com")]
    public void Email_Criar_ComValorInvalido_DeveRejeitar(string? valor)
    {
        var erro = Assert.Throws<ValorInvalidoException>(() => Email.Criar(valor));

        Assert.Equal("email", erro.Campo);
    }

    [Theory]
    [InlineData("ana@example.com")]
    [InlineData("ana.silva+cadastro@example.com")]
    [InlineData("ana@localhost")]
    public void Email_Criar_DeveValidarSintaxeSemConsultarDominio(string valor)
    {
        Assert.Equal(valor, Email.Criar(valor).Valor);
    }
}
