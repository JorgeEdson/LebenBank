using LebenBank.Core.Modulos.Investimentos.Interfaces;

namespace LebenBank.Core.Modulos.Investimentos.Entidades;

public sealed class TesouroDireto : Investimento, ITributavel
{
    public decimal TaxaAnual { get; }

    public TesouroDireto(decimal valorInicial, int prazoMeses, decimal taxaAnual)
        : base(valorInicial, prazoMeses)
    {
        TaxaAnual = taxaAnual;

        if (taxaAnual <= 0)
            AdicionarNotificacao("Taxa anual deve ser maior que zero.");
    }

    public override string Modalidade => "Tesouro Direto";

    public override decimal CalcularRendimentoBruto()
    {
        var taxaMensal = (decimal)Math.Pow(1 + (double)TaxaAnual, 1.0 / 12.0) - 1;
        var fator = (decimal)Math.Pow(1 + (double)taxaMensal, PrazoMeses);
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
