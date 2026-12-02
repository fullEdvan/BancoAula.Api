using BancoAula.Api.Data;
using BancoAula.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class ContaRepository : IContaRepository
{
  private readonly BancoContext _db;

  public ContaRepository(BancoContext db) => _db = db;

  public async Task<List<Conta>> ListarAsync(int pagina, int tamanho)
      => await _db.Contas
      .AsNoTracking()
      .OrderBy(c => c.Id)
      .Skip((pagina - 1) * tamanho)
      .Take(tamanho)
      .ToListAsync();

  public async Task<Conta?> ObterPorIdAsync(int id)
      => await _db.Contas.FindAsync(id);

  public async Task<Conta> AdicionarAsync(Conta conta)
  {
    _db.Contas.Add(conta);
    await _db.SaveChangesAsync();
    return conta;
  }

  public async Task AtualizarAsync(Conta conta)
      => await _db.SaveChangesAsync();

  public async Task RemoverAsync(Conta conta)
  {
    _db.Contas.Remove(conta);
    await _db.SaveChangesAsync();
  }

  public async Task<Conta?> ObterComTransacoesAsync(int id)
    => await _db.Contas
        .Include(c => c.Transacoes)
        .FirstOrDefaultAsync(c => c.Id == id);
}