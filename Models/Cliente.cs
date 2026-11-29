using System.Text.Json.Serialization;

namespace BancoAula.Api.Models;

public class Cliente
{
  public int Id { get; set; }
  public string Nome { get; set; } = "";
  public string Cpf { get; set; } = "";
  public string? Email { get; set; }
  public string? Cidade { get; set; }

  [JsonIgnore]
  public List<Conta> Contas { get; set; } = new();
  public List<Emprestimo> Emprestimos { get; set; } = new();
}
