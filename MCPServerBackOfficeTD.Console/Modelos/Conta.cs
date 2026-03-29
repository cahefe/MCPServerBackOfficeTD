namespace MCPServerBackOfficeTD.Console.Modelos;

public readonly record struct Conta(int UidInvestidor, string CodigoParticipante, string NumeroConta, int ContaId, string TipoConta, decimal Saldo)
{
    public override string ToString() => $"Conta: {NumeroConta}, Tipo: {TipoConta}, Saldo: {Saldo:C}";
}
