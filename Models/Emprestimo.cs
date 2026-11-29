namespace BancoAula.Api.Models;
using System.Text.Json.Serialization;

public class Emprestimo
{
  public int Id { get; set; }
  public decimal Valor { get; set; }
  public int Parcelas { get; set; }
  // public decimal TaxaJuros { get; set; }
  public DateTime DataContrato { get; set; } = DateTime.Now;
  
  public int ClienteId { get; set; }
  [JsonIgnore]
  public Cliente? Cliente { get; set; }
}