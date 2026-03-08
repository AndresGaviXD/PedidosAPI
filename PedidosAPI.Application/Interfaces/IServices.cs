using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PedidosAPI.Application.DTOs;

namespace PedidosAPI.Application.Interfaces;

public interface IClienteService
{
    Task<ClienteDto> CreateClienteAsync(CreateClienteDto dto);
}

public interface IProductoService
{
    Task<IEnumerable<ProductoDto>> GetProductosAsync(decimal? precioMin, decimal? precioMax, int? stockMin);
    Task<ProductoDto> UpdateProductoAsync(int id, UpdateProductoDto dto);
}

public interface IPedidoService
{
    Task<PedidoDto> CreatePedidoAsync(CreatePedidoDto dto);
    Task<PedidoDto> GetPedidoByIdAsync(int id);
}

public interface IAuthService
{
    Task<TokenDto?> LoginAsync(LoginDto dto);
}