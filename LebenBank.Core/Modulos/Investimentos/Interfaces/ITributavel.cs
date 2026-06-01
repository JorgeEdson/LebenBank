namespace LebenBank.Core.Modulos.Investimentos.Interfaces;

public interface ITributavel
{
    decimal CalcularImposto(decimal rendimentoBruto);
}
