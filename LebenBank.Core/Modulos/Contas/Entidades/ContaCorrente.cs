using LebenBank.Core.Modulos.Clientes.Entidades;

namespace LebenBank.Core.Modulos.Contas.Entidades;

public sealed class ContaCorrente : Conta
{
    public decimal LimiteChequeEspecial { get; }

    public ContaCorrente(string numero, string agencia, Cliente titular, decimal limiteChequeEspecial = 0m)
        : base(numero, agencia, titular)
    {
        LimiteChequeEspecial = limiteChequeEspecial;

        if (limiteChequeEspecial < 0)
            AdicionarNotificacao("Limite do cheque especial não pode ser negativo.");
    }

    public override string TipoConta => "Conta Corrente";

    public decimal SaldoDisponivel => Saldo + LimiteChequeEspecial;

    protected override bool ValidarSaque(decimal valor)
    {
        if (valor > SaldoDisponivel)
        {
            AdicionarNotificacao(
                "Saldo insuficiente, mesmo considerando o limite do cheque especial.");
            return false;
        }
        return true;
    }
}
