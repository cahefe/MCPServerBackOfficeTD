# Plano de Testes - MCPServerBackOfficeTD

## Resumo Executivo

Este documento descreve o plano de testes para a aplicação **MCPServerBackOfficeTD**, que implementa um servidor MCP (Model Context Protocol) para operações de BackOffice de Investimentos.

## Escopo dos Testes

### Funcionalidades a Testar

1. **CadastroInvestidor**
   - Obter informações de investidor (sem parâmetros)
   - Obter informações de investidor por conta
   - Obter contas de investidor por CPF ou UID

### Funcionalidades Não Incluídas Nesta Fase

- Testes de integração com MCP Server
- Testes de performance e carga
- Testes de segurança (LGPD)
- Testes de interface com banco de dados real

## Casos de Teste

### CT-001: Obter Informações de Investidor (Básico)

**Objetivo**: Validar que o método retorna uma string não vazia com informações de investidor

**Pré-condições**:
- A classe `CargaInformacoes` contém dados de teste inicializados
- Pelo menos um investidor existe na lista

**Passos**:
1. Chamar `CadastroInvestidor.ObterInformacoesInvestidor()`
2. Validar que o resultado não é nulo
3. Validar que o resultado não é uma string vazia

**Resultado Esperado**: Método retorna uma string contendo informações do investidor

**Status**: ✅ Implementado

---

### CT-002: Obter Informações de Investidor (Validação de Conteúdo)

**Objetivo**: Validar que as informações retornadas contêm todos os campos esperados

**Pré-condições**:
- A classe `CargaInformacoes` contém dados de teste inicializados

**Passos**:
1. Chamar `CadastroInvestidor.ObterInformacoesInvestidor()`
2. Validar que o resultado contém "Nome:"
3. Validar que o resultado contém "CPF:"
4. Validar que o resultado contém "Data de Nascimento:"
5. Validar que o resultado contém "Endereço:"
6. Validar que o resultado contém "Telefone:"
7. Validar que o resultado contém "Email:"

**Resultado Esperado**: Todos os campos estão presentes na resposta

**Status**: ✅ Implementado

---

### CT-003: Obter Informações de Investidor por Conta

**Objetivo**: Validar que é possível recuperar informações usando código de participante e número de conta

**Pré-condições**:
- Dados de contas existem em `CargaInformacoes.Contas`

**Passos**:
1. Chamar `CadastroInvestidor.ObterInformacoesInvestidorPorConta("111", "1111")`
2. Validar que o resultado não é vazio
3. Validar que a conta foi encontrada

**Resultado Esperado**: Informações da conta são retornadas

**Status**: 📋 Pendente de Implementação de Teste

---

### CT-004: Obter Contas de Investidor por CPF

**Objetivo**: Validar que é possível recuperar todas as contas de um investidor usando seu CPF

**Pré-condições**:
- Dados de investidores e contas existem

**Passos**:
1. Chamar `CadastroInvestidor.ObterContasInvestidor(cpf: "123.456.789-00", investidorUid: null)`
2. Validar que as contas foram retornadas
3. Validar que todas as contas pertencem ao investidor

**Resultado Esperado**: Lista de contas do investidor é retornada

**Status**: 📋 Pendente de Implementação de Teste

---

### CT-005: Obter Contas de Investidor por UID

**Objetivo**: Validar que é possível recuperar todas as contas de um investidor usando seu identificador único

**Pré-condições**:
- Dados de investidores e contas existem

**Passos**:
1. Chamar `CadastroInvestidor.ObterContasInvestidor(cpf: null, investidorUid: 11)`
2. Validar que as contas foram retornadas
3. Validar que todas as contas pertencem ao investidor

**Resultado Esperado**: Lista de contas do investidor é retornada

**Status**: 📋 Pendente de Implementação de Teste

---

## Dados de Teste

Os dados de teste são definidos em `CargaInformacoes` e incluem:

### Investidores

| UID | CPF | Nome | Data Nascimento |
|-----|-----|------|-----------------|
| 11 | 123.456.789-00 | João | 01/01/1990 |
| 12 | 987.654.321-00 | Maria | 15/05/1985 |
| 13 | 111.222.333-44 | Pedro | 22/12/1995 |
| 1 | 111.111.111-11 | Ana | 10/03/1992 |
| 100 | 222.222.222-22 | Carlos | 05/07/1988 |
| 12345 | 333.333.333-33 | Fernanda | 18/11/1993 |
| 999999 | 444.444.444-44 | Roberto | 25/02/1987 |

### Contas

Cada investidor possui uma ou mais contas com informações de tipo (Poupança, Corrente, Investimento) e saldo.

## Resultado dos Testes

| Teste | Status | Data Última Execução | Observações |
|-------|--------|---------------------|-------------|
| CT-001 | ✅ Passou | - | Teste básico funcionando |
| CT-002 | ✅ Passou | - | Validação de campos funcionando |
| CT-003 | 📋 Pendente | - | Aguardando implementação |
| CT-004 | 📋 Pendente | - | Aguardando implementação |
| CT-005 | 📋 Pendente | - | Aguardando implementação |

## Próximos Passos

1. Implementar testes para recuperação de contas
2. Adicionar testes de casos negativos (dados inválidos, não encontrados)
3. Implementar testes de integração com MCP Server
4. Adicionar testes de performance
5. Validar conformidade com LGPD

## Executar Testes

```bash
# Executar todos os testes
dotnet test

# Executar testes com saída detalhada
dotnet test -v detailed

# Executar um teste específico
dotnet test --filter "ObterInformacoesInvestidor"

# Executar com cobertura de código
dotnet test /p:CollectCoverage=true /p:CoverageFormat=cobertura
```

## Contato

Para dúvidas sobre os testes, entre em contato com a equipe de desenvolvimento.
