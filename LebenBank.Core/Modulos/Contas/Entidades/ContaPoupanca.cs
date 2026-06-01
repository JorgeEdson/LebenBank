using LebenBank.Core.Modulos.Clientes.Entidades;

namespace LebenBank.Core.Modulos.Contas.Entidades;

public sealed class ContaPoupanca : Conta
{
    public decimal TaxaRendimentoMensal { get; }

    public ContaPoupanca(string numero, string agencia, Cliente titular, decimal taxaRendimentoMensal = 0.005m)
        : base(numero, agencia, titular)
    {
        TaxaRendimentoMensal = taxaRendimentoMensal;

        if (taxaRendimentoMensal < 0)
            AdicionarNotificacao("Taxa de rendimento não pode ser negativa.");
    }

    public override string TipoConta => "Conta Poupança";

    protected override bool ValidarSaque(decimal valor)
    {
        if (valor > Saldo)
        {
            AdicionarNotificacao("Saldo insuficiente na poupança.");
            return false;
        }
        return true;
    }

    public decimal AplicarRendimento(int meses)
    {
        if (meses <= 0)
        {
            AdicionarNotificacao("Período em meses deve ser maior que zero.");
            return 0m;
        }
        if (!ContaEstaAtiva()) return 0m;

        var saldoAnterior = Saldo;
        var novoSaldo = saldoAnterior * (decimal)Math.Pow(1 + (double)TaxaRendimentoMensal, meses);
        var rendimento = Math.Round(novoSaldo - saldoAnterior, 2);

        if (rendimento > 0)
            AjustarSaldoInterno(rendimento);

        return rendimento;
    }
}
