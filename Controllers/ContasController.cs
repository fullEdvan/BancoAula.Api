using Microsoft.AspNetCore.Mvc;
using BancoAula.Api.Models;
using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;
using BancoAula.Api.Dtos;
using BancoAula.Api.Services;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContasController : ControllerBase
{
  private readonly IContaService _service;

  public ContasController(IContaService service) => _service = service;

  [HttpGet]
  public async Task<ActionResult<List<ContaResponseDto>>> Get()
    => Ok(await _service.ListarAsync());

  [HttpGet("{id:int}")]
  public async Task<ActionResult<ContaResponseDto>> GetPorId(int id)
    => Ok(await _service.ObterAsync(id));

  /*[HttpPost]
  public async Task<ActionResult<ContaResponseDto>> Criar(CriarContaDto dto)
  {
    var novaConta = await _service.CriarAsync(dto);
    return CreatedAtAction(nameof(GetPorId), new { id = novaConta.Id }, novaConta);
  }*/

  /*[HttpPost("{id:int}/depositos")]
public async Task<ActionResult<ContaResponseDto>> Depositar(
    int id, ValorDto dto)
    => Ok(await _service.DepositarAsync(id, dto.Valor));*/

  [HttpPost("{id:int}/saques")]
  public async Task<ActionResult<ContaResponseDto>> Sacar(
        int id, ValorDto dto)
        => Ok(await _service.SacarAsync(id, dto.Valor));

  /*[HttpPut("{id:int}")]
  public async Task<IActionResult> Atualizar(int id, Conta dados)
  {
    var conta = await _service.Contas.FindAsync(id);
    if (conta == null)
      return NotFound();

    conta.Tipo = dados.Tipo;
    conta.Saldo = dados.Saldo;
    conta.Ativa = dados.Ativa;

    await _service.SaveChangesAsync();
    return NoContent();
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Remover(int id)
  {
    var conta = await _service.Contas.FindAsync(id);
    if (conta == null) return NotFound();

    _service.Contas.Remove(conta);
    await _service.SaveChangesAsync();
    return NoContent();
  }*/
}
