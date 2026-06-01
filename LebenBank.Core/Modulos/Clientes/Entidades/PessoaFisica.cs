using LebenBank.Core.Compartilhado.ObjetosDeValor;

namespace LebenBank.Core.Modulos.Clientes.Entidades;

public sealed class PessoaFisica : Cliente
{
    public Cpf Cpf { get; }
    public DateOnly DataNascimento { get; }

    public PessoaFisica(
        string nome,
        Cpf cpf,
        DateOnly dataNascimento,
        Endereco endereco,
        Contato contato)
        : base(nome, endereco, contato)
    {
        Cpf = cpf!;
        DataNascimento = dataNascimento;

        if (cpf is null)
            AdicionarNotificacao("CPF é obrigatório.");

        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dataNascimento >= hoje)
            AdicionarNotificacao("Data de nascimento deve estar no passado.");
    }

    public int Idade
    {
        get
        {
            var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
            var idade = hoje.Year - DataNascimento.Year;
            if (DataNascimento > hoje.AddYears(-idade)) idade--;
            return idade;
        }
    }

    public override string DocumentoIdentificacao => Cpf.Formatado();
    public override string Tipo => "PF";
}
