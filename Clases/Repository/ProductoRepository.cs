using Clases.Data;
using Clases.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases.Repository
{
    public class ProductoRepository
    {
        public static void AgregarProducto(Producto producto)
        {
            using var context = new ApplicationDbContext();
            context.Productos.Add(producto);
            context.SaveChanges();
        }
        public static List<Producto> ObtenerProductos()
        {
            using var context = new ApplicationDbContext();
            return context.Productos.ToList();
        }

        public static Producto? ObtenerProductoPorNombre(string nombre)
        {
            using var context = new ApplicationDbContext();
            if (string.IsNullOrWhiteSpace(nombre))
                return null;
            return context.Productos.FirstOrDefault(p => p.Nombre == nombre);
        }
    }
}
