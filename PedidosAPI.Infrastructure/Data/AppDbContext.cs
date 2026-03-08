using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PedidosAPI.Domain.Entities;

namespace PedidosAPI.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoProducto> PedidoProductos => Set<PedidoProducto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Clientes");
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).ValueGeneratedOnAdd();
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
            e.Property(c => c.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(c => c.Email).IsUnique();
            e.Property(c => c.FechaRegistro).IsRequired();
        });

        modelBuilder.Entity<Producto>(e =>
        {
            e.ToTable("Productos");
            e.HasKey(p => p.Id);
            e.Property(p => p.Id).ValueGeneratedOnAdd();
            e.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
            e.Property(p => p.Precio).IsRequired().HasColumnType("decimal(18,2)");
            e.Property(p => p.Stock).IsRequired();
            e.Property(p => p.FechaCreacion).IsRequired();
        });

        modelBuilder.Entity<Pedido>(e =>
        {
            e.ToTable("Pedidos");
            e.HasKey(p => p.Id);
            e.Property(p => p.Id).ValueGeneratedOnAdd();
            e.Property(p => p.FechaPedido).IsRequired();
            e.Property(p => p.Total).IsRequired().HasColumnType("decimal(18,2)");

            e.HasOne(p => p.Cliente)
             .WithMany(c => c.Pedidos)
             .HasForeignKey(p => p.ClienteId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PedidoProducto>(e =>
        {
            e.ToTable("PedidoProductos");
            e.HasKey(pp => new { pp.PedidoId, pp.ProductoId });
            e.Property(pp => pp.Cantidad).IsRequired();

            e.HasOne(pp => pp.Pedido)
             .WithMany(p => p.PedidoProductos)
             .HasForeignKey(pp => pp.PedidoId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(pp => pp.Producto)
             .WithMany(p => p.PedidoProductos)
             .HasForeignKey(pp => pp.ProductoId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
