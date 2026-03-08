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

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repo;
    public ClienteService(IClienteRepository repo) => _repo = repo;

    public async Task<ClienteDto> CreateClienteAsync(CreateClienteDto dto)
    {
        var existing = await _repo.GetByEmailAsync(dto.Email);
        if (existing is not null)
            throw new InvalidOperationException($"Ya existe un cliente con el email '{dto.Email}'.");

        var cliente = new Cliente
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            FechaRegistro = DateTime.UtcNow
        };

        var created = await _repo.AddAsync(cliente);
        await _repo.SaveChangesAsync();

        return new ClienteDto(created.Id, created.Nombre, created.Email, created.FechaRegistro);
    }
}
