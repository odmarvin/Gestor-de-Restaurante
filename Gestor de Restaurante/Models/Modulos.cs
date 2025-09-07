using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Restaurante.Models
{
    public class Categoria
    {
        public int id { get; set; }
        public String nombre { get; set; }
    }

    public class Platillo
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public int categoriaId { get; set; }
        public decimal precio { get; set; }
    }

    public class DetalleOrden
    {
        public Platillo platillo { get; set; }
        public int cantidad { get; set; }
        public decimal subtotal => cantidad * platillo.precio;
    }
    
    public class Orden
    {
        public List<DetalleOrden> detalles { get; set; } = new List<DetalleOrden>();
        public decimal total => detalles.Sum(i => i.subtotal);
    }
}
