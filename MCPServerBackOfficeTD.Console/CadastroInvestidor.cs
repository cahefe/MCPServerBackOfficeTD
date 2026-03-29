using System.ComponentModel;
using ModelContextProtocol.Server;

namespace MCPServerBackOfficeTD.Console;

/// <summary>
/// Domínio de cadastro de investidores, permitindo interagir de várias forma, como obter informações; realizar inferências (considerando as regras de LGPD), ou até mesmo realizar operações de escrita, como atualizar ou criar um cadastro de investidor.
/// </summary>
[McpServerToolType]
public class CadastroInvestidor
{
    /// <summary>
    /// Retorna informações cadastrais detalhadas de um investidor a partir de um código de participante/número de conta informados. A resposta inclui detalhes como o identificador do investidor, CPF, número da conta, tipo de conta e saldo atual. Essa ferramenta é útil para obter uma visão geral das informações associadas a uma conta específica, facilitando a gestão e acompanhamento dos investimentos vinculados a essa conta.
    /// </summary>
    /// <param name="CodigoParticipante">Código do participante</param>
    /// <param name="NumeroConta">Número da conta</param>
    /// <returns></returns>
    /// <summary>
    /// Retorna informações cadastrais do primeiro investidor da base de dados.
    /// </summary>
    /// <returns></returns>
    [McpServerTool(Name = "Obter_Informacoes_Investidor")]
    [Description("Retorna informações cadastrais detalhadas de um investidor")]
    public static string ObterInformacoesInvestidor()
    {
        var investidor = CargaInformacoes.InvestidoresUnicos.FirstOrDefault();
        if (investidor.Equals(default))
            return "Nenhum investidor encontrado.";
        
        return $"Nome: {investidor.Nome}\nCPF: {investidor.CPF}\nData de Nascimento: {investidor.DataNascimento}\nEndereço: {investidor.Endereco}\nTelefone: {investidor.Telefone}\nEmail: {investidor.Email}";
    }

    [McpServerTool(Name = "Obter_Informacoes_Investidor_Por_Conta")]
    [Description("Retorna informações cadastrais detalhadas de um investidor a partir de um código de participante/número de conta informados")]
    public static string ObterInformacoesInvestidorPorConta(string CodigoParticipante, string NumeroConta)
    {
        var conta = CargaInformacoes.Contas.FirstOrDefault(c => c.CodigoParticipante == CodigoParticipante && c.NumeroConta == NumeroConta).ToString();
        if (string.IsNullOrEmpty(conta))
            return "Conta não encontrada.";
        return conta;
    }

    /// <summary>
    /// Retorna uma lista de contas de investimento vinculadas a um investidor, recebendo como entrada o CPF ou o identificador único do investidor. A resposta inclui detalhes como número da conta, tipo de conta e saldo atual. Essa ferramenta é útil para obter uma visão geral das contas associadas a um investidor específico, facilitando a gestão e acompanhamento de seus investimentos.
    /// </summary>
    /// <param name="cpf">Número do CPF do investidor</param>
    /// <param name="investidorUid">Identificador único do investidor</param>
    /// <returns></returns>
    [McpServerTool(Name = "Obter_Contas_Investidor")]
    [Description("Retorna uma lista de contas de investimento vinculadas a um investidor, recebendo como entrada o CPF ou o identificador único do investidor.")]
    public static string ObterContasInvestidor(string? cpf = null, long? investidorUid = null)
    {
        if (string.IsNullOrEmpty(cpf) && investidorUid == null)
            return "Erro: Forneça um CPF ou identificador do investidor.";

        var investidor = CargaInformacoes.InvestidoresUnicos.FirstOrDefault(i => (cpf != null && i.CPF == cpf) || (investidorUid != null && i.UidInvestidor == investidorUid));

        if (investidor.Equals(default))
            return "Não encontramos um investidor com as informações fornecidas.";

        var contasVinculadas = CargaInformacoes.Contas.Where(c => c.UidInvestidor == investidor.UidInvestidor).ToArray();

        if (contasVinculadas.Length == 0)
            return "Não encontramos contas vinculadas a esse investidor.";

        return string.Join(" | ", contasVinculadas.Select(c => c.ToString()));
    }
}