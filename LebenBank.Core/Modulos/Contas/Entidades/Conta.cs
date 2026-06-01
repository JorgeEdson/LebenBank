using LebenBank.Core.Compartilhado;
using LebenBank.Core.Modulos.Clientes.Entidades;
using LebenBank.Core.Modulos.Contas.ObjetosDeValor;
using static LebenBank.Core.Modulos.Contas.ObjetosDeValor.Transacao;

namespace LebenBank.Core.Modulos.Contas.Entidades;

public abstract class Conta : EntidadeBase
{
    private decimal _saldo;
    private readonly List<Transacao> _transacoes = new();

    public string Numero { get; }
    public string Agencia { get; }
    public Cliente Titular { get; }
    public DateTime DataAbertura { get; }
    public DateTime? DataEncerramento { get; private set; }
    public bool Ativa => DataEncerramento is null;
    public decimal Saldo => _saldo;
    public IReadOnlyList<Transacao> Transacoes => _transacoes.AsReadOnly();

    public abstract string TipoConta { get; }

    protected Conta(string numero, string agencia, Cliente titular)
    {
        Numero = numero?.Trim() ?? string.Empty;
        Agencia = agencia?.Trim() ?? string.Empty;
        Titular = titular!;
        DataAbertura = DateTime.UtcNow;
        _saldo = 0m;

        if (string.IsNullOrWhiteSpace(numero))
            AdicionarNotificacao("Número da conta é obrigatório.");
        if (string.IsNullOrWhiteSpace(agencia))
            AdicionarNotificacao("Agência é obrigatória.");
        if (titular is null)
            AdicionarNotificacao("Titular é obrigatório.");
    }

    public void Depositar(decimal valor)
    {
        if (!ContaEstaAtiva()) return;
        if (valor <= 0)
        {
            AdicionarNotificacao("Valor de depósito deve ser maior que zero.");
            return;
        }

        _saldo += valor;
        _transacoes.Add(new Transacao(TipoTransacao.Deposito, valor, Numero));
    }

    public virtual void Sacar(decimal valor)
    {
        if (!ContaEstaAtiva()) return;
        if (valor <= 0)
        {
            AdicionarNotificacao("Valor de saque deve ser maior que zero.");
            return;
        }

        if (!ValidarSaque(valor)) return;

        _saldo -= valor;
        _transacoes.Add(new Transacao(TipoTransacao.Saque, valor, Numero));
    }

    public void Transferir(Conta destino, decimal valor)
    {
        if (destino is null)
        {
            AdicionarNotificacao("Conta de destino é obrigatória.");
            return;
        }
        if (!ContaEstaAtiva()) return;
        if (!destino.Ativa)
        {
            AdicionarNotificacao($"Conta de destino {destino.Agencia}/{destino.Numero} está encerrada.");
            return;
        }

        if (ReferenceEquals(this, destino))
        {
            AdicionarNotificacao("Não é possível transferir para a mesma conta.");
            return;
        }

        if (valor <= 0)
        {
            AdicionarNotificacao("Valor de transferência deve ser maior que zero.");
            return;
        }

        if (!ValidarSaque(valor)) return;

        _saldo -= valor;
        destino._saldo += valor;

        _transacoes.Add(new Transacao(
            TipoTransacao.TransferenciaSaida, valor, Numero, destino.Numero));
        destino._transacoes.Add(new Transacao(
            TipoTransacao.TransferenciaEntrada, valor, destino.Numero, Numero));
    }

    public void Encerrar()
    {
        if (!ContaEstaAtiva()) return;
        if (_saldo != 0m)
        {
            AdicionarNotificacao("Só é possível encerrar uma conta com saldo zerado.");
            return;
        }

        DataEncerramento = DateTime.UtcNow;
    }

    public IReadOnlyList<Transacao> ObterExtrato(
        DateTime? inicio = null,
        DateTime? fim = null,
        TipoTransacao? tipo = null)
    {
        IEnumerable<Transacao> consulta = _transacoes;

        if (inicio.HasValue) consulta = consulta.Where(t => t.DataHora >= inicio.Value);
        if (fim.HasValue) consulta = consulta.Where(t => t.DataHora <= fim.Value);
        if (tipo.HasValue) consulta = consulta.Where(t => t.Tipo == tipo.Value);

        return consulta.OrderBy(t => t.DataHora).ToList().AsReadOnly();
    }

    protected abstract bool ValidarSaque(decimal valor);

    protected void AjustarSaldoInterno(decimal delta) => _saldo += delta;

    protected bool ContaEstaAtiva()
    {
        if (!Ativa)
        {
            AdicionarNotificacao($"Conta {Agencia}/{Numero} está encerrada.");
            return false;
        }
        return true;
    }
}
