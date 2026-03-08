using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Application.Interfaces;
using PedidosAPI.Domain.Entities;
using PedidosAPI.Domain.Interfaces;

namespace PedidosAPI.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IProductoRepository _productoRepo;

    public PedidoService(IPedidoRepository pedidoRepo, IClienteRepository clienteRepo, IProductoRepository productoRepo)
    {
        _pedidoRepo = pedidoRepo;
        _clienteRepo = clienteRepo;
        _productoRepo = productoRepo;
    }

    public async Task<PedidoDto> CreatePedidoAsync(CreatePedidoDto dto)
    {
        var cliente = await _clienteRepo.GetByIdAsync(dto.ClienteId)
            ?? throw new KeyNotFoundException($"Cliente con Id {dto.ClienteId} no encontrado.");

        var pedidoProductos = new List<PedidoProducto>();
        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var producto = await _productoRepo.GetByIdAsync(item.ProductoId)
                ?? throw new KeyNotFoundException($"Producto con Id {item.ProductoId} no encontrado.");

            if (producto.Stock < item.Cantidad)
                throw new InvalidOperationException(
                    $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, solicitado: {item.Cantidad}.");

            producto.Stock -= item.Cantidad;
            await _productoRepo.UpdateAsync(producto);

            total += producto.Precio * item.Cantidad;

            pedidoProductos.Add(new PedidoProducto
            {
                ProductoId = producto.Id,
                Cantidad = item.Cantidad,
                Producto = producto
            });
        }

        var pedido = new Pedido
        {
            ClienteId = dto.ClienteId,
            FechaPedido = DateTime.UtcNow,
            Total = total,
            PedidoProductos = pedidoProductos,
            Cliente = cliente
        };

        var created = await _pedidoRepo.AddAsync(pedido);
        await _pedidoRepo.SaveChangesAsync();
        return MapToDto(created);
    }

    public async Task<PedidoDto> GetPedidoByIdAsync(int id)
    {
        var pedido = await _pedidoRepo.GetByIdWithDetailsAsync(id)
            ?? throw new KeyNotFoundException($"Pedido con Id {id} no encontrado.");
        return MapToDto(pedido);
    }

    private static PedidoDto MapToDto(Pedido pedido) => new(
        pedido.Id,
        pedido.FechaPedido,
        pedido.Total,
        new ClienteDto(pedido.Cliente.Id, pedido.Cliente.Nombre, pedido.Cliente.Email, pedido.Cliente.FechaRegistro),
        pedido.PedidoProductos.Select(pp => new PedidoItemDto(
            pp.ProductoId,
            pp.Producto.Nombre,
            pp.Cantidad,
            pp.Producto.Precio,
            pp.Producto.Precio * pp.Cantidad
        )).ToList()
    );
}