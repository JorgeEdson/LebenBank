using LebenBank.Core.Compartilhado.Excecoes;

namespace LebenBank.Core.Modulos.Contas.ObjetosDeValor;

public sealed class Transacao
{
    public Guid Id { get; }
    public DateTime DataHora { get; }
    public TipoTransacao Tipo { get; }
    public decimal Valor { get; }
    public string ContaOrigem { get; }
    public string? ContaDestino { get; }
    public string? Descricao { get; }

    public Transacao(
        TipoTransacao tipo,
        decimal valor,
        string contaOrigem,
        string? contaDestino = null,
        string? descricao = null)
    {
        if (valor <= 0)
            throw new DadosInvalidosException("Valor da transação deve ser maior que zero.");
        if (string.IsNullOrWhiteSpace(contaOrigem))
            throw new DadosInvalidosException("Conta de origem é obrigatória.");

        var ehTransferencia =
            tipo == TipoTransacao.TransferenciaEntrada || tipo == TipoTransacao.TransferenciaSaida;

        if (ehTransferencia && string.IsNullOrWhiteSpace(contaDestino))
            throw new DadosInvalidosException("Conta de destino é obrigatória em transferências.");

        Id = Guid.NewGuid();
        DataHora = DateTime.UtcNow;
        Tipo = tipo;
        Valor = valor;
        ContaOrigem = contaOrigem;
        ContaDestino = ehTransferencia ? contaDestino : null;
        Descricao = descricao;
    }

    public enum TipoTransacao
    {
        Deposito,
        Saque,
        TransferenciaSaida,
        TransferenciaEntrada
    }
}
