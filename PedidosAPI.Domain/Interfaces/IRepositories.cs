using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PedidosAPI.Domain.Entities;

namespace PedidosAPI.Domain.Interfaces;

public interface IClienteRepository
{
    Task<Cliente?> GetByIdAsync(int id);
    Task<Cliente?> GetByEmailAsync(string email);
    Task<IEnumerable<Cliente>> GetAllAsync();
    Task<Cliente> AddAsync(Cliente cliente);
    Task SaveChangesAsync();
}

public interface IProductoRepository
{
    Task<Producto?> GetByIdAsync(int id);
    Task<IEnumerable<Producto>> GetAllAsync(decimal? precioMin, decimal? precioMax, int? stockMin);
    Task<Producto> AddAsync(Producto producto);
    Task UpdateAsync(Producto producto);
    Task SaveChangesAsync();
}

public interface IPedidoRepository
{
    Task<Pedido?> GetByIdWithDetailsAsync(int id);
    Task<Pedido> AddAsync(Pedido pedido);
    Task SaveChangesAsync();
}
