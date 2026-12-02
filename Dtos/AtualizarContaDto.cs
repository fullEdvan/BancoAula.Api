using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class AtualizarContaDto
{
  [Required]
  public string Tipo { get; set; } = string.Empty;
  public bool Ativa { get; set; }
}