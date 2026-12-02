using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class CriarContaDto
{
  [Required]
  public int ClienteId { get; set; }

  [Range(1000, 999999)]
  public int Numero { get; set; }

  [Required]
  public string Tipo { get; set; } = "Corrente";

  [Range(0, 1000000)]
  public decimal SaldoInicial { get; set; }
}