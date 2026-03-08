using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PedidosAPI.Domain.Entities;
using PedidosAPI.Domain.Interfaces;
using PedidosAPI.Infrastructure.Data;

namespace PedidosAPI.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _ctx;
    public ProductoRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Producto?> GetByIdAsync(int id) =>
        _ctx.Productos.FindAsync(id).AsTask();

    public async Task<IEnumerable<Producto>> GetAllAsync(decimal? precioMin, decimal? precioMax, int? stockMin)
    {
        var query = _ctx.Productos.AsQueryable();

        if (precioMin.HasValue) query = query.Where(p => p.Precio >= precioMin.Value);
        if (precioMax.HasValue) query = query.Where(p => p.Precio <= precioMax.Value);
        if (stockMin.HasValue) query = query.Where(p => p.Stock >= stockMin.Value);

        return await query.ToListAsync();
    }

    public async Task<Producto> AddAsync(Producto producto)
    {
        _ctx.Productos.Add(producto);
        return producto;
    }

    public Task UpdateAsync(Producto producto)
    {
        _ctx.Productos.Update(producto);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => _ctx.SaveChangesAsync();
}