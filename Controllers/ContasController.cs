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

  /// <summary>
  /// Busca uma conta pelo identificador.
  /// </summary>
  /// <param name="id">Id da conta.</param>
  /// <response code="200">Conta encontrada.</response>
  /// <response code="404">Conta não existe.</response>
  [HttpGet("{id:int}")]
  [ProducesResponseType(typeof(ContaResponseDto), 200)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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

  /// <summary>
  /// Realiza um saque na conta informada.
  /// </summary>
  /// <param name="id">Id da conta.</param>
  /// <param name="dto">Valor a ser sacado.</param>
  /// <response code="200">Saque realizado com sucesso.</response>
  /// <response code="404">Conta não encontrada.</response>
  /// <response code="422">Saldo insuficiente para o saque.</response>
  [HttpPost("{id:int}/saques")]
  [ProducesResponseType(typeof(ContaResponseDto), 200)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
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
