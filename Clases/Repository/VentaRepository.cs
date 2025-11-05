using Clases.Data;
using Clases.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases.Repository
{
    public class VentaRepository
    {
        public static void AgregarVenta(Venta venta)
        {
            using var context = new ApplicationDbContext();
            context.Ventas.Add(venta);
            context.SaveChanges();
        }

        public List<Venta> VentaPorCliente(int clienteId)
        {
            using var context = new ApplicationDbContext();
            return context.Ventas
                .Where(v => v.ClienteId == clienteId)
                .Include(v => v.Cliente)
                .Include(v => v.Items)
                    .ThenInclude(i => i.Producto)
                .OrderByDescending(v => v.FechaVenta)
                .ToList();
        }

        public static Venta RegistrarVenta(Venta venta)
        {
            if (venta == null || venta.Items == null || venta.Items.Count == 0)
                return null;

            using var context = new ApplicationDbContext();

            var cliente = context.Clientes.Find(venta.ClienteId);
            if (cliente == null)
                return null;

            var detallesPreparados = new List<DetalleVenta>();
            foreach (var item in venta.Items)
            {
                if (item == null || item.Cantidad <= 0)
                    return null;

                var producto = context.Productos.Find(item.ProductoId);
                if (producto == null)
                    return null;

                var detalle = new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio
                };

                detallesPreparados.Add(detalle);
            }

            venta.Items = detallesPreparados;
            venta.Total = venta.Items.Sum(d => d.Total);
            venta.FechaVenta = venta.FechaVenta == default ? DateTime.UtcNow : venta.FechaVenta;

            context.Ventas.Add(venta);
            context.SaveChanges();

            return venta;
        }
    }
}
