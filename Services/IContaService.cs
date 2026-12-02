using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services;

public interface IContaService
{
  Task<List<ContaResponseDto>> ListarAsync(int pagina, int tamanho);
  Task<List<TransacaoResponseDto>> ListarTransacoesAsync(int id);
  Task<ContaResponseDto> ObterAsync(int id);
  Task<ContaResponseDto> CriarAsync(CriarContaDto dto);
  Task<ContaResponseDto> DepositarAsync(int id, decimal valor);
  Task<ContaResponseDto> SacarAsync(int id, decimal valor);
  Task<ContaResponseDto> AtualizarAsync(int id, AtualizarContaDto dto);
  Task RemoverAsync(int id);
}