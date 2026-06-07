using Microsoft.EntityFrameworkCore;

namespace GestionDevoluciones.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        [Precision(18, 2)] public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}

