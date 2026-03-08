using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosAPI.Application.DTOs;

public record CreateClienteDto(string Nombre, string Email);
public record ClienteDto(int Id, string Nombre, string Email, DateTime FechaRegistro);

public record CreateProductoDto(string Nombre, decimal Precio, int Stock);
public record UpdateProductoDto(decimal Precio, int Stock);
public record ProductoDto(int Id, string Nombre, decimal Precio, int Stock, DateTime FechaCreacion);

public record CreatePedidoItemDto(int ProductoId, int Cantidad);
public record CreatePedidoDto(int ClienteId, List<CreatePedidoItemDto> Items);
public record PedidoItemDto(int ProductoId, string NombreProducto, int Cantidad, decimal PrecioUnitario, decimal Subtotal);
public record PedidoDto(
    int Id,
    DateTime FechaPedido,
    decimal Total,
    ClienteDto Cliente,
    List<PedidoItemDto> Productos
);

public record LoginDto(string Username, string Password);
public record TokenDto(string Token, string Role, DateTime Expiration);
