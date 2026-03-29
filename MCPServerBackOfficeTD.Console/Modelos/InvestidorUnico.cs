namespace MCPServerBackOfficeTD.Console.Modelos;

public readonly record struct InvestidorUnico(int UidInvestidor, string CPF, string? Nome = null, string? DataNascimento = null, string? Endereco = null, string? Telefone = null, string? Email = null)
{
    public override string ToString() => $"UidInvestidor: {UidInvestidor}, CPF: {CPF}, Nome: {Nome}, DataNascimento: {DataNascimento}, Endereco: {Endereco}, Telefone: {Telefone}, Email: {Email}";
}