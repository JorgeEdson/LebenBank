using LebenBank.Core.Compartilhado;
using LebenBank.Core.Modulos.Clientes.Entidades;
using LebenBank.Core.Modulos.Contas.Entidades;
using LebenBank.Core.Modulos.Emprestimos.ObjetosDeValor;

namespace LebenBank.Core.Modulos.Emprestimos.Entidades;

public abstract class Emprestimo : EntidadeBase
{
    public Cliente Cliente { get; }
    public decimal ValorSolicitado { get; }
    public int PrazoMeses { get; }

    public abstract string Modalidade { get; }
    public abstract decimal TaxaJurosMensal { get; }

    protected Emprestimo(Cliente cliente, decimal valorSolicitado, int prazoMeses)
    {
        Cliente = cliente!;
        ValorSolicitado = valorSolicitado;
        PrazoMeses = prazoMeses;

        if (cliente is null)
            AdicionarNotificacao("Cliente é obrigatório.");
        if (valorSolicitado <= 0)
            AdicionarNotificacao("Valor solicitado deve ser maior que zero.");
        if (prazoMeses <= 0)
            AdicionarNotificacao("Prazo (em meses) deve ser maior que zero.");
    }

    protected virtual bool ValidarElegibilidade(IEnumerable<Conta> contasDoCliente)
    {
        if (contasDoCliente is null)
        {
            AdicionarNotificacao("A lista de contas do cliente é obrigatória.");
            return false;
        }

        if (!contasDoCliente.Any(c => c.Ativa))
        {
            AdicionarNotificacao(
                "Cliente precisa possuir ao menos uma conta ativa para contratar empréstimo.");
            return false;
        }

        return true;
    }

    public ResultadoEmprestimo? Simular(IEnumerable<Conta> contasDoCliente)
    {
        if (!Valido) return null;
        if (!ValidarElegibilidade(contasDoCliente)) return null;

        var taxa = TaxaJurosMensal;
        var pmt = CalcularParcelaPrice(ValorSolicitado, taxa, PrazoMeses);
        var parcelas = MontarPlanoPagamento(pmt, taxa);

        var totalAPagar = Math.Round(pmt * PrazoMeses, 2);
        var totalJuros = Math.Round(totalAPagar - ValorSolicitado, 2);

        return new ResultadoEmprestimo(
            Modalidade: Modalidade,
            ValorSolicitado: ValorSolicitado,
            PrazoMeses: PrazoMeses,
            TaxaJurosMensal: taxa,
            ValorParcela: Math.Round(pmt, 2),
            TotalAPagar: totalAPagar,
            TotalJuros: totalJuros,
            Parcelas: parcelas);
    }

    private static decimal CalcularParcelaPrice(decimal principal, decimal taxa, int prazo)
    {
        if (taxa == 0m) return principal / prazo;

        var i = (double)taxa;
        var n = prazo;
        var fator = Math.Pow(1 + i, n);
        var pmt = (double)principal * (i * fator) / (fator - 1);
        return (decimal)pmt;
    }

    private IReadOnlyList<ParcelaEmprestimo> MontarPlanoPagamento(decimal pmt, decimal taxa)
    {
        var parcelas = new List<ParcelaEmprestimo>(PrazoMeses);
        var saldo = ValorSolicitado;

        for (var n = 1; n <= PrazoMeses; n++)
        {
            var juros = Math.Round(saldo * taxa, 2);
            var amortizacao = Math.Round(pmt - juros, 2);
            saldo = Math.Round(saldo - amortizacao, 2);
            if (n == PrazoMeses) saldo = 0m;

            parcelas.Add(new ParcelaEmprestimo(
                Numero: n,
                Valor: Math.Round(pmt, 2),
                Juros: juros,
                Amortizacao: amortizacao,
                SaldoDevedor: saldo));
        }

        return parcelas.AsReadOnly();
    }
}
