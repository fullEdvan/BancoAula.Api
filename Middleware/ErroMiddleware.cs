using BancoAula.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Middleware;

public class ErroMiddleware
{
  private readonly RequestDelegate _next;

  public ErroMiddleware(RequestDelegate next) => _next = next;

  public async Task InvokeAsync(HttpContext context)
  {
    try
    {
      await _next(context);
    }
    catch (Exception ex)
    {
      await TratarAsync(context, ex);
    }
  }
  private static (int, string) Classificar(Exception ex) => ex switch
  {
    KeyNotFoundException => (404, "Não encontrado"),
    SaldoInsuficienteException => (422, "Regra violada"),
    ArgumentException => (400, "Requisição inválida"),
    _ => (500, "Erro interno")
  };

  private static async Task TratarAsync(HttpContext context, Exception ex)
  {
    var (status, titulo) = Classificar(ex);
    var problema = new ProblemDetails
    {
      Status = status,
      Title = titulo,
      Detail = status == 500
            ? "Ocorreu um erro inesperado."
            : ex.Message
    };
    context.Response.StatusCode = status;
    await context.Response.WriteAsJsonAsync(problema);
  }
}