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
  public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();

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

    // facultativo, pois omitido usa a convenção automática do EF Core
    mb.Entity<Conta>()
      .HasOne(c => c.Cliente)
      .WithMany(c => c.Contas)
      .HasForeignKey(c => c.ClienteId);

    mb.Entity<Agencia>().HasData(
      new Agencia { Id = 1, Nome = "Centro", Cidade = "Campo Grande" },
      new Agencia { Id = 2, Nome = "Norte", Cidade = "Dourados" });

    mb.Entity<Cliente>().HasData(
      new Cliente { Id = 1, Nome = "Ana Souza", Cpf = "111.111.111-11" },
      new Cliente { Id = 2, Nome = "Bruno Lima", Cpf = "222.222.222-22" });

    mb.Entity<Emprestimo>()
      .Property(e => e.Valor).HasPrecision(12, 2);
  }
}