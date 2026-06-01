using LebenBank.Core.Compartilhado.ObjetosDeValor;

namespace LebenBank.Core.Modulos.Clientes.Entidades;

public sealed class PessoaJuridica : Cliente
{
    public Cnpj Cnpj { get; }
    public DateOnly DataFundacao { get; }

    public string RazaoSocial => Nome;

    public PessoaJuridica(
        string razaoSocial,
        Cnpj cnpj,
        DateOnly dataFundacao,
        Endereco endereco,
        Contato contato)
        : base(razaoSocial, endereco, contato)
    {
        Cnpj = cnpj!;
        DataFundacao = dataFundacao;

        if (cnpj is null)
            AdicionarNotificacao("CNPJ é obrigatório.");

        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dataFundacao > hoje)
            AdicionarNotificacao("Data de fundação não pode ser futura.");
    }

    public override string DocumentoIdentificacao => Cnpj.Formatado();
    public override string Tipo => "PJ";
}
