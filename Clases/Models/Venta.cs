using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases.Models
{
    public class Venta
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public DateTime FechaVenta { get; set; } = DateTime.UtcNow;

        public List<DetalleVenta> Items { get; set; } = new List<DetalleVenta>();

        public decimal Total { get; set; }
    }
}
