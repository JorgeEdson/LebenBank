namespace LebenBank.Core.Modulos.Emprestimos.ObjetosDeValor;

public sealed record ResultadoEmprestimo(
    string Modalidade,
    decimal ValorSolicitado,
    int PrazoMeses,
    decimal TaxaJurosMensal,
    decimal ValorParcela,
    decimal TotalAPagar,
    decimal TotalJuros,
    IReadOnlyList<ParcelaEmprestimo> Parcelas);
