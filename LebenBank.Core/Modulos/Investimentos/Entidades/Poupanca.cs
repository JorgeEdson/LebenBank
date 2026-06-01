namespace LebenBank.Core.Modulos.Investimentos.Entidades;

public sealed class Poupanca : Investimento
{
    public decimal TaxaMensal { get; }

    public Poupanca(decimal valorInicial, int prazoMeses, decimal taxaMensal = 0.005m)
        : base(valorInicial, prazoMeses)
    {
        TaxaMensal = taxaMensal;
    }

    public override string Modalidade => "Poupança";

    public override decimal CalcularRendimentoBruto()
    {
        var fator = (decimal)Math.Pow(1 + (double)TaxaMensal, PrazoMeses);
        return ValorInicial * fator - ValorInicial;
    }
}
