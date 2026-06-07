using GestionDevoluciones.Models;
using Microsoft.EntityFrameworkCore;
public class DetallePedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    [Precision(18, 2)] public decimal PrecioUnitario { get; set; }
    // Propiedades de navegación
    public Pedido Pedido { get; set; }
    public Producto Producto { get; set; }
}