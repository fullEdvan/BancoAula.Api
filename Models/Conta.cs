namespace BancoAula.Api.Models;
using System.ComponentModel.DataAnnotations;

public class Conta
{
  public int Id { get; set; }

  [Range(1000, 999999)]
  public int Numero { get; set; }

  [Required]
  public string Tipo { get; set; } = "Corrente";

  [Range(0, 1000000)]
  public decimal Saldo { get; set; }
  public bool Ativa { get; set; } = true;

  public int ClienteId { get; set; }
  public Cliente? Cliente { get; set; }

  public int? AgenciaId { get; set; }
  public Agencia? Agencia { get; set; }

  public List<Transacao> Transacoes { get; set; } = new();
}