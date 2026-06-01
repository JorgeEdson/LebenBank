using LebenBank.Core.Modulos.Clientes.Entidades;
using LebenBank.Core.Modulos.Contas.Entidades;

namespace LebenBank.Core.Modulos.Emprestimos.Entidades;

public sealed class EmprestimoConsignado : Emprestimo
{
    public EmprestimoConsignado(Cliente cliente, decimal valorSolicitado, int prazoMeses)
        : base(cliente, valorSolicitado, prazoMeses)
    {
    }

    public override string Modalidade => "Empréstimo Consignado";

    public override decimal TaxaJurosMensal => 0.018m;

    protected override bool ValidarElegibilidade(IEnumerable<Conta> contasDoCliente)
    {
        if (!base.ValidarElegibilidade(contasDoCliente))
            return false;

        if (Cliente is not PessoaFisica)
        {
            AdicionarNotificacao("Empréstimo consignado é exclusivo para pessoas físicas.");
            return false;
        }

        var temVinculo = contasDoCliente.Any(c => c is ContaSalario && c.Ativa);
        if (!temVinculo)
        {
            AdicionarNotificacao(
                "Empréstimo consignado exige conta salário ativa que comprove vínculo.");
            return false;
        }

        return true;
    }
}
