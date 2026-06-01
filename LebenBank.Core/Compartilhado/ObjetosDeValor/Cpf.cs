using LebenBank.Core.Compartilhado.Excecoes;

namespace LebenBank.Core.Compartilhado.ObjetosDeValor;

public sealed record Cpf
{
    public string Numero { get; }

    public Cpf(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new DadosInvalidosException("CPF é obrigatório.");

        var digitos = new string(numero.Where(char.IsDigit).ToArray());

        if (!EhValido(digitos))
            throw new DadosInvalidosException($"CPF inválido: {numero}");

        Numero = digitos;
    }

    public string Formatado() =>
        $"{Numero[..3]}.{Numero.Substring(3, 3)}.{Numero.Substring(6, 3)}-{Numero.Substring(9, 2)}";

    public override string ToString() => Formatado();

    private static bool EhValido(string cpf)
    {
        if (cpf.Length != 11) return false;
        if (cpf.All(c => c == cpf[0])) return false;

        var primeiroDigito = CalcularDigito(cpf, tamanho: 9);
        if (primeiroDigito != cpf[9] - '0') return false;

        var segundoDigito = CalcularDigito(cpf, tamanho: 10);
        return segundoDigito == cpf[10] - '0';
    }

    private static int CalcularDigito(string cpf, int tamanho)
    {
        var pesoInicial = tamanho + 1;
        var soma = 0;
        for (var i = 0; i < tamanho; i++)
            soma += (cpf[i] - '0') * (pesoInicial - i);

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
