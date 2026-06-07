using GestionDevoluciones.Models;
using Microsoft.EntityFrameworkCore;
public class Pedido
{
    public int Id { get; set; }
    public DateTime FechaPedido { get; set; }
    [Precision(18, 2)] public decimal Total { get; set; }
    public string Estado { get; set; }
    public int ClienteId { get; set; }
    // Propiedades de navegación
    public Cliente Cliente { get; set; }
    public ICollection<DetallePedido> Detalles { get; set; }
}