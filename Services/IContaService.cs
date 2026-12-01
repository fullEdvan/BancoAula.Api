using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services;

public interface IContaService
{
  Task<List<ContaResponseDto>> ListarAsync();
  Task<ContaResponseDto> ObterAsync(int id);
  Task<ContaResponseDto> CriarAsync(CriarContaDto dto);
  Task<ContaResponseDto> SacarAsync(int id, decimal valor);
}