using BancoAula.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Data;

public class BancoContext : DbContext
{
  public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }

  public DbSet<Cliente> Clientes => Set<Cliente>();
  public DbSet<Agencia> Agencias => Set<Agencia>();
  public DbSet<Conta> Contas => Set<Conta>();
  public DbSet<Transacao> Transacoes => Set<Transacao>();
}