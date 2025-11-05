using Clases.Data;
using Clases.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases.Repository
{
    public class DetalleVentaRepository
    {
        public static void AgregarDetalleVenta(DetalleVenta detalleVenta)
        {
            using var context = new ApplicationDbContext();
            context.DetalleVenta.Add(detalleVenta);
            context.SaveChanges();
        }
    }
}
