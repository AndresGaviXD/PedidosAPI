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

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _ctx;
    public PedidoRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Pedido?> GetByIdWithDetailsAsync(int id) =>
        _ctx.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.PedidoProductos)
                .ThenInclude(pp => pp.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pedido> AddAsync(Pedido pedido)
    {
        _ctx.Pedidos.Add(pedido);
        return pedido;
    }

    public Task SaveChangesAsync() => _ctx.SaveChangesAsync();
}