using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Application.Interfaces;

namespace Pedidos.WebAPI.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;
    public PedidosController(IPedidoService service) => _service = service;

    [HttpPost]
    [Authorize(Roles = "Admin,Cliente")]
    public async Task<IActionResult> Create([FromBody] CreatePedidoDto dto)
    {
        try
        {
            var pedido = await _service.CreatePedidoAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = pedido.Id }, pedido);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Cliente")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var pedido = await _service.GetPedidoByIdAsync(id);
            return Ok(pedido);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}