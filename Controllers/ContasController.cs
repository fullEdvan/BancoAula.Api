using Microsoft.AspNetCore.Mvc;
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
  [ProducesResponseType(typeof(List<ContaResponseDto>), 200)]
  public async Task<ActionResult<List<ContaResponseDto>>> Get(
    [FromQuery] int pagina = 1, 
    [FromQuery] int tamanho = 10)
    => Ok(await _service.ListarAsync(pagina, tamanho));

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

  [HttpGet("{id:int}/transacoes")]
  public async Task<ActionResult<List<TransacaoResponseDto>>> ListarTransacoes(int id)
  => Ok(await _service.ListarTransacoesAsync(id));

  

  [HttpPost]
  public async Task<ActionResult<ContaResponseDto>> Criar(CriarContaDto dto)
  {
    var novaConta = await _service.CriarAsync(dto);
    return CreatedAtAction(nameof(GetPorId), new { id = novaConta.Id }, novaConta);
  }

  /// <summary>
  /// Realiza um depósito na conta informada.
  /// </summary>
  /// <param name="id">Id da conta.</param>
  /// <param name="dto">Objeto contendo o valor a ser depositado.</param>
  /// <response code="200">Depósito realizado com sucesso.</response>
  /// <response code="400">Valor de depósito inválido.</response>
  /// <response code="404">Conta não encontrada.</response>
  [HttpPost("{id:int}/depositos")]
  [ProducesResponseType(typeof(ContaResponseDto), 200)]
  [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  public async Task<ActionResult<ContaResponseDto>> Depositar(
    int id, ValorDto dto)
    => Ok(await _service.DepositarAsync(id, dto.Valor));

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

  [HttpPut("{id:int}")]
  public async Task<IActionResult> Atualizar(int id, AtualizarContaDto dto)
  {
    await _service.AtualizarAsync(id, dto);
    return NoContent();
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Remover(int id)
  {
    await _service.RemoverAsync(id);
    return NoContent();
  }
}
