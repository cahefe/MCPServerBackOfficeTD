namespace MCPServerBackOfficeTD.Console;

/// <summary>
/// Representação dos dados disponíveis para os testes, simulando uma carga de informações que poderia ser obtida de um banco de dados ou outra fonte de dados. Esses dados são usados para validar o comportamento do sistema em diferentes cenários, garantindo que as funcionalidades relacionadas a investidores e contas estejam funcionando corretamente.
/// </summary>
public static class CargaInformacoes
{
    public static readonly InvestidorUnico[] InvestidoresUnicos =
    [
        new InvestidorUnico(11, "123.456.789-00", "João", "01/01/1990", "Rua Principal, 100", "(11) 98765-4321", "joao@email.com"),
        new InvestidorUnico(12, "987.654.321-00", "Maria", "15/05/1985", "Avenida Central, 200", "(21) 99876-5432", "maria@email.com"),
        new InvestidorUnico(13, "111.222.333-44", "Pedro", "22/12/1995", "Rua Secundária, 300", "(31) 98765-4321", "pedro@email.com"),
        new InvestidorUnico(1, "111.111.111-11", "Ana", "10/03/1992", "Rua Terciária, 400", "(41) 98765-4321", "ana@email.com"),
        new InvestidorUnico(100, "222.222.222-22", "Carlos", "05/07/1988", "Rua Quarta, 500", "(51) 98765-4321", "carlos@email.com"),
        new InvestidorUnico(12345, "333.333.333-33", "Fernanda", "18/11/1993", "Rua Quinta, 600", "(61) 98765-4321", "fernanda@email.com"),
        new InvestidorUnico(999999, "444.444.444-44", "Roberto", "25/02/1987", "Rua Sexta, 700", "(71) 98765-4321", "roberto@email.com")
    ];
    public static readonly Conta[] Contas =
    [
        new Conta(11, "111", "1111", 1001, "Poupança", 50000m),
        new Conta(11, "111", "1112", 1002, "Investimento", 150000m),
        new Conta(11, "222", "2221", 1003, "Corrente", 25000m),
        new Conta(12, "222", "2222", 1004, "Poupança", 75000m),
        new Conta(13, "333", "3331", 1005, "Investimento", 200000m),
        new Conta(1, "111", "1111", 1006, "Poupança", 40000m),
        new Conta(100, "222", "2222", 1007, "Corrente", 60000m),
        new Conta(12345, "333", "3333", 1008, "Investimento", 250000m),
        new Conta(999999, "444", "4444", 1009, "Poupança", 100000m)
    ];
}