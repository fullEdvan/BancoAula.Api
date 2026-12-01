namespace BancoAula.Api.Exceptions;

public class SaldoInsuficienteException : Exception
{
  public SaldoInsuficienteException(string mensagem) : base(mensagem) { }
}