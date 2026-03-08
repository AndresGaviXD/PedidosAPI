using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Application.Interfaces;

namespace Pedidos.WebAPI.Controllers;

[ApiController]
[Route("api/productos")]
[Authorize]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;
    public ProductosController(IProductoService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Admin,Cliente")]
    public async Task<IActionResult> GetAll(
        [FromQuery] decimal? precioMin,
        [FromQuery] decimal? precioMax,
        [FromQuery] int? stockMin)
    {
        var productos = await _service.GetProductosAsync(precioMin, precioMax, stockMin);
        return Ok(productos);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductoDto dto)
    {
        try
        {
            var producto = await _service.UpdateProductoAsync(id, dto);
            return Ok(producto);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}