using LebenBank.Core.Compartilhado;
using LebenBank.Core.Modulos.Investimentos.Interfaces;
using LebenBank.Core.Modulos.Investimentos.ObjetosDeValor;

namespace LebenBank.Core.Modulos.Investimentos.Entidades;

public abstract class Investimento : EntidadeBase, IRendavel
{
    public decimal ValorInicial { get; }
    public int PrazoMeses { get; }

    public abstract string Modalidade { get; }

    protected Investimento(decimal valorInicial, int prazoMeses)
    {
        ValorInicial = valorInicial;
        PrazoMeses = prazoMeses;

        if (valorInicial <= 0)
            AdicionarNotificacao("Valor inicial deve ser maior que zero.");
        if (prazoMeses <= 0)
            AdicionarNotificacao("Prazo (em meses) deve ser maior que zero.");
    }

    public abstract decimal CalcularRendimentoBruto();

    protected virtual decimal CalcularImposto(decimal rendimentoBruto) =>
        this is ITributavel tributavel ? tributavel.CalcularImposto(rendimentoBruto) : 0m;

    public ResultadoInvestimento? Simular()
    {
        if (!Valido) return null;

        var bruto = Math.Round(CalcularRendimentoBruto(), 2);
        var imposto = Math.Round(CalcularImposto(bruto), 2);
        var liquido = bruto - imposto;

        return new ResultadoInvestimento(
            Modalidade: Modalidade,
            ValorInicial: ValorInicial,
            PrazoMeses: PrazoMeses,
            RendimentoBruto: bruto,
            Imposto: imposto,
            RendimentoLiquido: liquido,
            ValorFinalBruto: ValorInicial + bruto,
            ValorFinalLiquido: ValorInicial + liquido);
    }
}
