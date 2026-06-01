using LebenBank.Core.Modulos.Clientes.Entidades;
using static LebenBank.Core.Modulos.Contas.ObjetosDeValor.Transacao;

namespace LebenBank.Core.Modulos.Contas.Entidades;

public sealed class ContaSalario : Conta
{
    public int LimiteSaquesMensais { get; }

    public ContaSalario(string numero, string agencia, Cliente titular, int limiteSaquesMensais = 5)
        : base(numero, agencia, titular)
    {
        LimiteSaquesMensais = limiteSaquesMensais;

        if (limiteSaquesMensais <= 0)
            AdicionarNotificacao("Limite de saques mensais deve ser maior que zero.");
    }

    public override string TipoConta => "Conta Salário";

    public int SaquesNoMes(DateTime referencia) =>
        Transacoes.Count(t => t.Tipo == TipoTransacao.Saque
                              && t.DataHora.Year == referencia.Year
                              && t.DataHora.Month == referencia.Month);

    protected override bool ValidarSaque(decimal valor)
    {
        if (valor > Saldo)
        {
            AdicionarNotificacao("Saldo insuficiente na conta salário.");
            return false;
        }

        if (SaquesNoMes(DateTime.UtcNow) >= LimiteSaquesMensais)
        {
            AdicionarNotificacao($"Limite mensal de {LimiteSaquesMensais} saques atingido.");
            return false;
        }

        return true;
    }
}
