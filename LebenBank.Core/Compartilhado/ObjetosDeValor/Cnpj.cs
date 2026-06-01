using LebenBank.Core.Compartilhado.Excecoes;

namespace LebenBank.Core.Compartilhado.ObjetosDeValor;

public sealed record Cnpj
{
    private static readonly int[] PesosPrimeiroDigito =
        [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    private static readonly int[] PesosSegundoDigito =
        [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    public string Numero { get; }

    public Cnpj(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new DadosInvalidosException("CNPJ é obrigatório.");

        var digitos = new string(numero.Where(char.IsDigit).ToArray());

        if (!EhValido(digitos))
            throw new DadosInvalidosException($"CNPJ inválido: {numero}");

        Numero = digitos;
    }

    public string Formatado() =>
        $"{Numero[..2]}.{Numero.Substring(2, 3)}.{Numero.Substring(5, 3)}/{Numero.Substring(8, 4)}-{Numero.Substring(12, 2)}";

    public override string ToString() => Formatado();

    private static bool EhValido(string cnpj)
    {
        if (cnpj.Length != 14) return false;
        if (cnpj.All(c => c == cnpj[0])) return false;

        var primeiroDigito = CalcularDigito(cnpj, PesosPrimeiroDigito);
        if (primeiroDigito != cnpj[12] - '0') return false;

        var segundoDigito = CalcularDigito(cnpj, PesosSegundoDigito);
        return segundoDigito == cnpj[13] - '0';
    }

    private static int CalcularDigito(string cnpj, int[] pesos)
    {
        var soma = 0;
        for (var i = 0; i < pesos.Length; i++)
            soma += (cnpj[i] - '0') * pesos[i];

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
