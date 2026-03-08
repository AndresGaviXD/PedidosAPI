using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosAPI.Domain.Entities;

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime FechaPedido { get; set; }
    public decimal Total { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public ICollection<PedidoProducto> PedidoProductos { get; set; } = new List<PedidoProducto>();
}
