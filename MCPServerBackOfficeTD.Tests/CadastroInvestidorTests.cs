namespace MCPServerBackOfficeTD.Tests;

public class CadastroInvestidorTests
{
    [Fact]
    public void ObterInformacoesInvestidor_DeveRetornarStringNaoVazia()
    {
        // Act
        var resultado = CadastroInvestidor.ObterInformacoesInvestidor();

        // Assert
        Assert.NotNull(resultado);
        Assert.NotEmpty(resultado);
    }

    [Fact]
    public void ObterInformacoesInvestidor_DeveConterInformacoesEsperadas()
    {
        // Act
        var resultado = CadastroInvestidor.ObterInformacoesInvestidor();

        // Assert
        Assert.Contains("Nome:", resultado);
        Assert.Contains("CPF:", resultado);
        Assert.Contains("Data de Nascimento:", resultado);
        Assert.Contains("Endereço:", resultado);
        Assert.Contains("Telefone:", resultado);
        Assert.Contains("Email:", resultado);
    }

    [Fact]
    public void ObterInformacoesInvestidor_DeveConterValoresEspecificos()
    {
        // Act
        var resultado = CadastroInvestidor.ObterInformacoesInvestidor();

        // Assert
        Assert.Contains("João", resultado);
        Assert.Contains("123.456.789-00", resultado);
        Assert.Contains("01/01/1990", resultado);
        Assert.Contains("joao@email.com", resultado);
    }

    [Fact]
    public void ObterContasInvestidor_ComCpf_DeveRetornarContas()
    {
        // Arrange
        var cpf = "123.456.789-00";

        // Act
        var resultado = CadastroInvestidor.ObterContasInvestidor(cpf: cpf);

        // Assert
        Assert.NotNull(resultado);
        Assert.NotEmpty(resultado);
        Assert.Contains("Conta:", resultado);
        Assert.Contains("Tipo:", resultado);
        Assert.Contains("Saldo:", resultado);
    }

    [Fact]
    public void ObterContasInvestidor_ComInvestidorUid_DeveRetornarContas()
    {
        // Arrange
        long investidorUid = 12345;

        // Act
        var resultado = CadastroInvestidor.ObterContasInvestidor(investidorUid: investidorUid);

        // Assert
        Assert.NotNull(resultado);
        Assert.NotEmpty(resultado);
        Assert.Contains("Conta:", resultado);
    }

    [Fact]
    public void ObterContasInvestidor_SemParametros_DeveRetornarMensagemErro()
    {
        // Act
        var resultado = CadastroInvestidor.ObterContasInvestidor();

        // Assert
        Assert.NotNull(resultado);
        Assert.Contains("Erro:", resultado);
        Assert.Contains("Forneça um CPF ou identificador do investidor", resultado);
    }

    [Fact]
    public void ObterContasInvestidor_ComCpfVazioEInvestidorUidNulo_DeveRetornarMensagemErro()
    {
        // Act
        var resultado = CadastroInvestidor.ObterContasInvestidor(cpf: "", investidorUid: null);

        // Assert
        Assert.NotNull(resultado);
        Assert.Contains("Erro:", resultado);
    }

    [Fact]
    public void ObterContasInvestidor_DeveRetornarMultiplasContas()
    {
        // Arrange
        var cpf = "123.456.789-00";

        // Act
        var resultado = CadastroInvestidor.ObterContasInvestidor(cpf: cpf);

        // Assert
        var contas = resultado.Split(" | ");
        Assert.Equal(3, contas.Length);
    }

    [Fact]
    public void ObterContasInvestidor_DeveConterDetalhesDeContas()
    {
        // Arrange
        var cpf = "123.456.789-00";

        // Act
        var resultado = CadastroInvestidor.ObterContasInvestidor(cpf: cpf);

        // Assert
        Assert.Contains("Poupança", resultado);
        Assert.Contains("Investimento", resultado);
        Assert.Contains("Corrente", resultado);
        Assert.Contains("R$ 50.000,00", resultado);
        Assert.Contains("R$ 150.000,00", resultado);
        Assert.Contains("R$ 25.000,00", resultado);
    }

    [Theory]
    [InlineData("123.456.789-00")]
    [InlineData("987.654.321-00")]
    [InlineData("111.222.333-44")]
    public void ObterContasInvestidor_ComDiferentesCpfs_DeveRetornarValorValido(string cpf)
    {
        // Act
        var resultado = CadastroInvestidor.ObterContasInvestidor(cpf: cpf);

        // Assert
        Assert.NotNull(resultado);
        Assert.NotEmpty(resultado);
        Assert.DoesNotContain("Erro:", resultado);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(999999)]
    public void ObterContasInvestidor_ComDiferentesInvestidorUids_DeveRetornarValorValido(long investidorUid)
    {
        // Act
        var resultado = CadastroInvestidor.ObterContasInvestidor(investidorUid: investidorUid);

        // Assert
        Assert.NotNull(resultado);
        Assert.NotEmpty(resultado);
        Assert.DoesNotContain("Erro:", resultado);
    }
}
