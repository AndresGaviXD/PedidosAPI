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

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _ctx;
    public ClienteRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Cliente?> GetByIdAsync(int id) =>
        _ctx.Clientes.FindAsync(id).AsTask();

    public Task<Cliente?> GetByEmailAsync(string email) =>
        _ctx.Clientes.FirstOrDefaultAsync(c => c.Email == email);

    public async Task<IEnumerable<Cliente>> GetAllAsync() =>
        await _ctx.Clientes.ToListAsync();

    public async Task<Cliente> AddAsync(Cliente cliente)
    {
        _ctx.Clientes.Add(cliente);
        return cliente;
    }

    public Task SaveChangesAsync() => _ctx.SaveChangesAsync();
}