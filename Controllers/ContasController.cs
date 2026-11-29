using Microsoft.AspNetCore.Mvc;
using BancoAula.Api.Models;
using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContasController : ControllerBase
{
  private readonly BancoContext _db;

  public ContasController(BancoContext db) => _db = db;

  [HttpGet]
  public async Task<ActionResult<List<Conta>>> Get()
    => Ok(await _db.Contas
                  .AsNoTracking()
                  .ToListAsync());

  [HttpGet("{id:int}")]
  public async Task<ActionResult<Conta>> GetPorId(int id)
  {
    var conta = await _db.Contas
                        .AsNoTracking()
                        .Include(c => c.Cliente)
                        .FirstOrDefaultAsync(c => c.Id == id);

    if (conta == null) return NotFound();
    return Ok(conta);
  }

  [HttpPost]
  public async Task<ActionResult<Conta>> Criar(Conta novaConta)
  {
    _db.Contas.Add(novaConta);
    await _db.SaveChangesAsync();
    return CreatedAtAction(nameof(GetPorId), new { id = novaConta.Id }, novaConta);
  }

  [HttpPost("{id:int}/depositos")]
  public async Task<ActionResult<Conta>> Depositar(int id, ValorDto valorDto)
  {
    if (valorDto.Valor <= 0)
      return BadRequest("O valor do depósito deve ser maior que zero.");

    var conta = await _db.Contas.FindAsync(id);

    if (conta == null)
      return NotFound();

    conta.Saldo += valorDto.Valor;
    await _db.SaveChangesAsync();
    return Ok(conta);
  }

  [HttpPut("{id:int}")]
  public async Task<IActionResult> Atualizar(int id, Conta dados)
  {
    var conta = await _db.Contas.FindAsync(id);
    if (conta == null)
      return NotFound();

    conta.Tipo = dados.Tipo;
    conta.Saldo = dados.Saldo;
    conta.Ativa = dados.Ativa;
  
    await _db.SaveChangesAsync();
    return NoContent();
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Remover(int id)
  {
    var conta = await _db.Contas.FindAsync(id);
    if (conta == null) return NotFound();

    _db.Contas.Remove(conta);
    await _db.SaveChangesAsync();
    return NoContent();
  }
}

public record ValorDto(decimal Valor);