public class Devolucion
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public DateTime FechaDevolucion { get; set; }
    public string Motivo { get; set; }
    public string Estado { get; set; }
    // Propiedad de navegación
    public Pedido Pedido { get; set; }
}