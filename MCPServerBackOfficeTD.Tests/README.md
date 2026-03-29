# MCPServerBackOfficeTD.Tests

Projeto de testes unitários para a solução **MCPServerBackOfficeTD**.

## Descrição

Este projeto contém os testes automatizados para validar o comportamento das funcionalidades do servidor MCP (Model Context Protocol) de BackOffice de Investimentos.

## Framework de Testes

- **xUnit**: Framework de testes utilizado para os testes unitários.
- **.NET 10.0**: Versão do framework alvo.

## Estrutura de Testes

Os testes estão organizados por funcionalidades:

- **CadastroInvestidorTests.cs**: Testes para as operações de cadastro e recuperação de informações de investidores.

## Executar Testes

### Via Visual Studio
1. Abra o **Test Explorer** (Test > Test Explorer)
2. Clique em **Run All Tests**

### Via Terminal (dotnet CLI)
```bash
dotnet test
```

### Via Terminal (com cobertura de código)
```bash
dotnet test /p:CollectCoverage=true
```

## Padrão de Testes

Os testes seguem o padrão **AAA (Arrange-Act-Assert)**:

```csharp
[Fact]
public void NomeDoTeste()
{
    // Arrange - Preparar dados
    var entrada = ...;
    
    // Act - Executar a ação
    var resultado = ClasseSoTeste.Metodo(entrada);
    
    // Assert - Validar o resultado
    Assert.NotNull(resultado);
}
```

## Configuração e Dados de Teste

Os dados de teste são carregados através da classe `CargaInformacoes` que simula dados de um banco de dados, incluindo:

- **InvestidoresUnicos**: Rrecords de investidores para testes
- **Contas**: Records de contas de investimento para testes

## Plano de Testes

Veja [TESTES.md](TESTES.md) para o plano detalhado de testes.
