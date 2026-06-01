using System.Text.RegularExpressions;
using LebenBank.Core.Compartilhado.Excecoes;

namespace LebenBank.Core.Compartilhado.ObjetosDeValor;

public sealed record Contato
{
    private static readonly Regex EmailRegex =
        new(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.Compiled);

    public string Telefone { get; }
    public string Email { get; }

    public Contato(string telefone, string email)
    {
        var telefoneDigitos = new string((telefone ?? string.Empty).Where(char.IsDigit).ToArray());
        if (telefoneDigitos.Length < 10 || telefoneDigitos.Length > 11)
            throw new DadosInvalidosException("Telefone inválido. Deve conter DDD + número (10 ou 11 dígitos).");

        if (string.IsNullOrWhiteSpace(email) || !EmailRegex.IsMatch(email))
            throw new DadosInvalidosException("E-mail inválido.");

        Telefone = telefoneDigitos;
        Email = email.Trim().ToLowerInvariant();
    }
}
