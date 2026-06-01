namespace LebenBank.Core.Compartilhado.Excecoes;

public sealed class DadosInvalidosException : Exception
{
    public DadosInvalidosException(string mensagem) : base(mensagem)
    {
    }
}
