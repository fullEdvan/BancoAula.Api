using BancoAula.Api.Models;

namespace BancoAula.Api.Repositories;

public interface IContaRepository
{
  Task<List<Conta>> ListarAsync(int pagina, int tamanho);
  Task<Conta?> ObterPorIdAsync(int id);
  Task<Conta> AdicionarAsync(Conta conta);
  Task AtualizarAsync(Conta conta);
  Task RemoverAsync(Conta conta);
  Task<Conta?> ObterComTransacoesAsync(int id);
}