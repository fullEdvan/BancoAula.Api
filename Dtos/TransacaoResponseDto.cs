namespace BancoAula.Api.Dtos;

public class TransacaoResponseDto
{
  public int Id { get; set; }
  public string Tipo { get; set; } = string.Empty;
  public decimal Valor { get; set; }
  public DateTime DataHora { get; set; }
}