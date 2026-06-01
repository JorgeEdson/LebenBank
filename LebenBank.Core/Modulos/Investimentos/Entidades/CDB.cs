using LebenBank.Core.Modulos.Investimentos.Interfaces;

namespace LebenBank.Core.Modulos.Investimentos.Entidades;

public sealed class CDB : Investimento, ITributavel
{
    public decimal TaxaMensal { get; }

    public CDB(decimal valorInicial, int prazoMeses, decimal taxaMensal = 0.009m)
        : base(valorInicial, prazoMeses)
    {
        TaxaMensal = taxaMensal;
    }

    public override string Modalidade => "CDB";

    public override decimal CalcularRendimentoBruto()
    {
        var fator = (decimal)Math.Pow(1 + (double)TaxaMensal, PrazoMeses);
        return ValorInicial * fator - ValorInicial;
    }

    public decimal CalcularImposto(decimal rendimentoBruto)
    {
        var aliquota = PrazoMeses switch
        {
            <= 6 => 0.225m,
            <= 12 => 0.20m,
            <= 24 => 0.175m,
            _ => 0.15m
        };

        return rendimentoBruto * aliquota;
    }
}
