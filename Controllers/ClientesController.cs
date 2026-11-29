using Microsoft.AspNetCore.Mvc;
using BancoAula.Api.Models;
using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ClientesController : ControllerBase
{
  private readonly BancoContext _db;

  public ClientesController(BancoContext db) => _db = db;

  [HttpGet]
  public async Task<ActionResult<List<Cliente>>> Get()
    => Ok(await _db.Clientes.AsNoTracking().ToListAsync());

  [HttpGet("{id:int}")]
  public async Task<ActionResult<Cliente>> GetPorId(int id)
  {
    var cliente = await _db.Clientes
                          .AsNoTracking()
                          .FirstOrDefaultAsync(c => c.Id == id);

    if (cliente == null) return NotFound();
    return Ok(cliente);
  }

  [HttpGet("{id:int}/emprestimos")]
  public async Task<ActionResult<List<Emprestimo>>> GetEmprestimosPorCliente(int id)
  {
    var clienteExiste = await _db.Clientes.AnyAsync(c => c.Id == id);
    if (!clienteExiste) return NotFound();

    var emprestimos = await _db.Emprestimos
                              .AsNoTracking()
                              .Where(e => e.ClienteId == id)
                              .ToListAsync();

    return Ok(emprestimos);
  }

  [HttpPost]
  public async Task<ActionResult<Cliente>> Criar(Cliente novoCliente)
  {
    _db.Clientes.Add(novoCliente);
    await _db.SaveChangesAsync();
    return CreatedAtAction(nameof(GetPorId), new { id = novoCliente.Id }, novoCliente);
  }
}