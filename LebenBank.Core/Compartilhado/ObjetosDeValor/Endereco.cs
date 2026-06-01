using LebenBank.Core.Compartilhado.Excecoes;

namespace LebenBank.Core.Compartilhado.ObjetosDeValor;

public sealed record Endereco
{
    public string Logradouro { get; }
    public string Numero { get; }
    public string? Complemento { get; }
    public string Bairro { get; }
    public string Cidade { get; }
    public string Estado { get; }
    public string Cep { get; }

    public Endereco(
        string logradouro,
        string numero,
        string bairro,
        string cidade,
        string estado,
        string cep,
        string? complemento = null)
    {
        if (string.IsNullOrWhiteSpace(logradouro))
            throw new DadosInvalidosException("Logradouro é obrigatório.");
        if (string.IsNullOrWhiteSpace(numero))
            throw new DadosInvalidosException("Número é obrigatório.");
        if (string.IsNullOrWhiteSpace(bairro))
            throw new DadosInvalidosException("Bairro é obrigatório.");
        if (string.IsNullOrWhiteSpace(cidade))
            throw new DadosInvalidosException("Cidade é obrigatória.");
        if (string.IsNullOrWhiteSpace(estado) || estado.Length != 2)
            throw new DadosInvalidosException("Estado deve estar no formato UF (2 letras).");

        var cepDigitos = new string(cep?.Where(char.IsDigit).ToArray() ?? []);
        if (cepDigitos.Length != 8)
            throw new DadosInvalidosException("CEP inválido. Deve conter 8 dígitos.");

        Logradouro = logradouro.Trim();
        Numero = numero.Trim();
        Bairro = bairro.Trim();
        Cidade = cidade.Trim();
        Estado = estado.Trim().ToUpperInvariant();
        Cep = cepDigitos;
        Complemento = string.IsNullOrWhiteSpace(complemento) ? null : complemento.Trim();
    }

    public override string ToString()
    {
        var compl = string.IsNullOrWhiteSpace(Complemento) ? string.Empty : $" - {Complemento}";
        return $"{Logradouro}, {Numero}{compl} - {Bairro}, {Cidade}/{Estado} - CEP {Cep}";
    }
}
