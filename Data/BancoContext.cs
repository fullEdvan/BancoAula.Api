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

  protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Cliente>()
            .HasIndex(c => c.Cpf).IsUnique();

        mb.Entity<Cliente>()
            .Property(c => c.Nome).HasMaxLength(100);

        mb.Entity<Conta>()
            .Property(c => c.Saldo).HasPrecision(12, 2);

        mb.Entity<Conta>()
            .HasIndex(c => c.Numero).IsUnique();

        mb.Entity<Conta>()
            .HasOne(c => c.Cliente).WithMany(c => c.Contas)
            .HasForeignKey(c => c.ClienteId);
    }
}