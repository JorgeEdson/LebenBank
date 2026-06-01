namespace LebenBank.Core.Modulos.Emprestimos.ObjetosDeValor;

public sealed record ParcelaEmprestimo(
    int Numero,
    decimal Valor,
    decimal Juros,
    decimal Amortizacao,
    decimal SaldoDevedor);
