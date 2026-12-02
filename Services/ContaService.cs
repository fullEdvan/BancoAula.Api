using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models;
using BancoAula.Api.Repositories;

namespace BancoAula.Api.Services;

public class ContaService : IContaService
{
  private readonly IContaRepository _repo;

  public ContaService(IContaRepository repo)
  {
    _repo = repo;
  }

  public async Task<List<ContaResponseDto>> ListarAsync(int pagina, int tamanho)
  {
    if (pagina < 1) pagina = 1;
    if (tamanho < 1) tamanho = 10;
    if (tamanho > 100) tamanho = 100;

    var contas = await _repo.ListarAsync(pagina, tamanho);
    return contas.Select(Mapear).ToList();
  }

  public async Task<List<TransacaoResponseDto>> ListarTransacoesAsync(int id)
  {
    var conta = await _repo.ObterComTransacoesAsync(id)
        ?? throw new KeyNotFoundException(
            $"Conta {id} não encontrada.");

    return conta.Transacoes
        .Select(t => new TransacaoResponseDto
        {
          Id = t.Id,
          Tipo = t.Tipo,
          Valor = t.Valor,
          DataHora = t.DataHora
        })
        .ToList();
  }

  public async Task<ContaResponseDto> ObterAsync(int id)
  {
    var conta = await _repo.ObterPorIdAsync(id)
        ?? throw new KeyNotFoundException(
            $"Conta {id} não encontrada.");
    return Mapear(conta);
  }

  public async Task<ContaResponseDto> CriarAsync(CriarContaDto dto)
  {
    var conta = new Conta
    {
      ClienteId = dto.ClienteId,
      Numero = dto.Numero,
      Tipo = dto.Tipo,
      Saldo = dto.SaldoInicial
    };

    await _repo.AdicionarAsync(conta);
    return Mapear(conta);
  }

  public async Task<ContaResponseDto> DepositarAsync(int id, decimal valor)
  {
    var conta = await _repo.ObterPorIdAsync(id)
        ?? throw new KeyNotFoundException(
            $"Conta {id} não encontrada.");

    conta.Saldo += valor;
    conta.Transacoes.Add(new Transacao
    {
      Descricao = "Depósito via API",
      Tipo = "Deposito",
      Valor = valor
    });
    
    await _repo.AtualizarAsync(conta);
    return Mapear(conta);
  }

  public async Task<ContaResponseDto> SacarAsync(int id, decimal valor)
  {
    var conta = await _repo.ObterPorIdAsync(id)
        ?? throw new KeyNotFoundException(
            $"Conta {id} não encontrada.");

    if (conta.Saldo < valor)
      throw new SaldoInsuficienteException(
          "Saldo insuficiente.");

    conta.Saldo -= valor;
    await _repo.AtualizarAsync(conta);
    return Mapear(conta);
  }

  private static ContaResponseDto Mapear(Conta c) => new ContaResponseDto
  {
    Id = c.Id,
    Numero = c.Numero,
    Tipo = c.Tipo,
    Saldo = c.Saldo
  };

  public async Task<ContaResponseDto> AtualizarAsync(int id, AtualizarContaDto dto)
  {
    var conta = await _repo.ObterPorIdAsync(id)
        ?? throw new KeyNotFoundException(
            $"Conta {id} não encontrada.");

    conta.Tipo = dto.Tipo;
    conta.Ativa = dto.Ativa;

    await _repo.AtualizarAsync(conta);
    return Mapear(conta);
  }

  public async Task RemoverAsync(int id)
  {
    var conta = await _repo.ObterPorIdAsync(id)
        ?? throw new KeyNotFoundException($"Conta {id} não encontrada.");

    await _repo.RemoverAsync(conta);
  }
}
