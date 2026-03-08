using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Application.Interfaces;

namespace PedidosAPI.Application.Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;

    // Usuarios en memoria para pruebas
    private static readonly Dictionary<string, (string Password, string Role)> _users = new()
    {
        { "admin",   ("Admin123!", "Admin") },
        { "cliente", ("Cliente123!", "Cliente") }
    };

    public AuthService(IConfiguration config) => _config = config;

    public Task<TokenDto?> LoginAsync(LoginDto dto)
    {
        if (!_users.TryGetValue(dto.Username.ToLower(), out var user))
            return Task.FromResult<TokenDto?>(null);

        if (user.Password != dto.Password)
            return Task.FromResult<TokenDto?>(null);

        return Task.FromResult<TokenDto?>(GenerateToken(dto.Username, user.Role));
    }

    private TokenDto GenerateToken(string username, string role)
    {
        var jwtSettings = _config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiration = DateTime.UtcNow.AddHours(8);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: creds
        );

        return new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), role, expiration);
    }
}