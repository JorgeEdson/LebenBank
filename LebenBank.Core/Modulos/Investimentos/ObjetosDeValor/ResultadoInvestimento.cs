namespace LebenBank.Core.Modulos.Investimentos.ObjetosDeValor;

public sealed record ResultadoInvestimento(
    string Modalidade,
    decimal ValorInicial,
    int PrazoMeses,
    decimal RendimentoBruto,
    decimal Imposto,
    decimal RendimentoLiquido,
    decimal ValorFinalBruto,
    decimal ValorFinalLiquido);
