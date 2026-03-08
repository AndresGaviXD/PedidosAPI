using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Application.Interfaces;
using PedidosAPI.Domain.Interfaces;

namespace PedidosAPI.Application.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repo;
    public ProductoService(IProductoRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProductoDto>> GetProductosAsync(decimal? precioMin, decimal? precioMax, int? stockMin)
    {
        var productos = await _repo.GetAllAsync(precioMin, precioMax, stockMin);
        return productos.Select(p => new ProductoDto(p.Id, p.Nombre, p.Precio, p.Stock, p.FechaCreacion));
    }

    public async Task<ProductoDto> UpdateProductoAsync(int id, UpdateProductoDto dto)
    {
        var producto = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Producto con Id {id} no encontrado.");

        producto.Precio = dto.Precio;
        producto.Stock = dto.Stock;

        await _repo.UpdateAsync(producto);
        await _repo.SaveChangesAsync();

        return new ProductoDto(producto.Id, producto.Nombre, producto.Precio, producto.Stock, producto.FechaCreacion);
    }
}
