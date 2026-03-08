using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosAPI.Domain.Entities;

public class PedidoProducto
{
    public int PedidoId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public Pedido Pedido { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}
