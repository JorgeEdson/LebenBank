using LebenBank.Core.Modulos.Clientes.Entidades;

namespace LebenBank.Core.Modulos.Emprestimos.Entidades;

public sealed class EmprestimoPessoal : Emprestimo
{
    public EmprestimoPessoal(Cliente cliente, decimal valorSolicitado, int prazoMeses)
        : base(cliente, valorSolicitado, prazoMeses)
    {
    }

    public override string Modalidade => "Empréstimo Pessoal";

    public override decimal TaxaJurosMensal => 0.035m;
}
