using Clases.Data;
using Clases.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases.Repository
{
    public class ClienteRepository
    {
        public static void AgregarCliente(Cliente cliente)
        {
            using var context = new ApplicationDbContext();
            context.Clientes.Add(cliente);
            context.SaveChanges();
        }

        public static List<Cliente> ObtenerClientes()
        {
            using var context = new ApplicationDbContext();
            return context.Clientes.ToList();
        }

        public static Cliente? ObtenerClientePorDni(string dni)
        {
            using var context = new ApplicationDbContext();
            if (string.IsNullOrWhiteSpace(dni))
                return null;
            return context.Clientes.FirstOrDefault(c => c.Dni == dni);
        }

    }
}
