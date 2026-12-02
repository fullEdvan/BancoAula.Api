using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public class ValorDto
{
    [Range(0.01, 1000000, ErrorMessage = "O valor deve estar de 0,01 a 1.000.000.")]
    public decimal Valor { get; set; }
}