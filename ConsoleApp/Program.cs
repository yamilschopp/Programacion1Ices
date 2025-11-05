using System;
using System.Linq;
using Clases.Models;
using Clases.Repository;
using Clases.Data;

while (true)
{
    Console.WriteLine("\n🔹 Menú principal");
    Console.WriteLine("1. Registrar nuevo producto");
    Console.WriteLine("2. Registrar nuevo cliente");
    Console.WriteLine("3. Registrar nueva venta");
    Console.WriteLine("4. Estadísticas de ventas por cliente");
    Console.Write("Seleccione una opción: ");

    var opcion = Console.ReadLine();
    Console.WriteLine();
    switch (opcion)
    {
        case "1":
            Console.WriteLine("Ingrese el nombre del producto: ");
            var nombreProducto = Console.ReadLine();
            Console.WriteLine("Ingrese la descripción del producto: ");
            var descripcionProducto = Console.ReadLine();
            Console.WriteLine("Ingrese el precio del producto: ");
            var precioProducto = decimal.Parse(Console.ReadLine() ?? "0");

            var nuevoProducto = new Producto
            {
                Nombre = nombreProducto,
                Descripcion = descripcionProducto,
                Precio = precioProducto
            };
            ProductoRepository.AgregarProducto(nuevoProducto);
            Console.WriteLine("Producto registrado exitosamente.");
            break;

        case "2":
            Console.WriteLine("Ingrese el nombre del cliente: ");
            var nombreCliente = Console.ReadLine();
            Console.WriteLine("Ingrese el DNI del cliente: ");
            var dniCliente = Console.ReadLine();
            Console.WriteLine("Ingrese el numero de telefono del cliente: ");
            var telefonoCliente = Console.ReadLine();
            Console.WriteLine("Ingrese la direcciion del cliente: ");
            var direccionCliente = Console.ReadLine();
            var nuevoCliente = new Cliente
            {
                Nombre = nombreCliente,
                Dni = dniCliente,
                Telefono = telefonoCliente,
                Direccion = direccionCliente
            };
            ClienteRepository.AgregarCliente(nuevoCliente);
            Console.WriteLine("Cliente registrado exitosamente.");
            break;

        case "3":
            Console.WriteLine("Ingrese el DNI del cliente para la venta: ");
            var clienteDni = Console.ReadLine();
            var clienteSeleccionado = ClienteRepository.ObtenerClientePorDni(clienteDni);
            if (clienteSeleccionado == null)
            {
                Console.WriteLine("Cliente no encontrado. Asegúrese de que el cliente exista.");
                break;
            }

            Console.WriteLine("Ingrese la fecha de la venta (YYYY-MM-DD) o deje vacío para hoy:");
            var fechaInput = Console.ReadLine();
            DateTime fechaVenta;
            if (string.IsNullOrWhiteSpace(fechaInput))
            {
                fechaVenta = DateTime.UtcNow;
            }
            else if (!DateTime.TryParse(fechaInput, out fechaVenta))
            {
                Console.WriteLine("Fecha inválida.");
                break;
            }

            var nuevaVenta = new Venta
            {
                ClienteId = clienteSeleccionado.Id,
                FechaVenta = fechaVenta
            };

            while (true)
            {
                Console.WriteLine("Ingrese el nombre del producto a agregar (o 'fin' para terminar): ");
                var productoNombre = Console.ReadLine();
                if (string.Equals(productoNombre, "fin", StringComparison.OrdinalIgnoreCase))
                    break;

                var producto = ProductoRepository.ObtenerProductoPorNombre(productoNombre);
                if (producto == null)
                {
                    Console.WriteLine("Producto no encontrado. Intente nuevamente.");
                    continue;
                }

                Console.Write($"Ingrese la cantidad para '{producto.Nombre}': ");
                if (!int.TryParse(Console.ReadLine(), out var cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("Cantidad inválida.");
                    continue;
                }

                var detalle = new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = cantidad
                    // PrecioUnitario se establecerá en el repositorio al guardar
                };

                nuevaVenta.Items.Add(detalle);
                Console.WriteLine($"Agregado {cantidad} x {producto.Nombre}.");
            }

            if (!nuevaVenta.Items.Any())
            {
                Console.WriteLine("La venta debe contener al menos un item.");
                break;
            }

            var ventaGuardada = VentaRepository.RegistrarVenta(nuevaVenta);
            if (ventaGuardada == null)
            {
                Console.WriteLine("No se pudo registrar la venta. Revise los datos e intente nuevamente.");
                break;
            }

            Console.WriteLine($"Venta registrada. Id: {ventaGuardada.Id}, Total: {ventaGuardada.Total:C}");
            break;

        case "4":
            Console.WriteLine("Ingrese el DNI del cliente para el reporte: ");
            var dniReporte = Console.ReadLine();
            var clienteReporte = ClienteRepository.ObtenerClientePorDni(dniReporte);
            if (clienteReporte == null)
            {
                Console.WriteLine("Cliente no encontrado. Asegúrese de que el cliente exista.");
                break;
            }

            var ventasPorCliente = new VentaRepository().VentaPorCliente(clienteReporte.Id);
            if (ventasPorCliente == null || !ventasPorCliente.Any())
            {
                Console.WriteLine("No se encontraron ventas para el cliente.");
                break;
            }

            Console.WriteLine($"Ventas para cliente: {clienteReporte.Nombre} (DNI: {clienteReporte.Dni})");
            foreach (var v in ventasPorCliente)
            {
                Console.WriteLine($"\nVenta Id: {v.Id} Fecha: {v.FechaVenta:yyyy-MM-dd} Total: {v.Total:C}");
                if (v.Items != null && v.Items.Any())
                {
                    Console.WriteLine("Detalles:");
                    foreach (var it in v.Items)
                    {
                        var nombreProd = it.Producto?.Nombre ?? "[Producto eliminado]";
                        Console.WriteLine($" - {nombreProd} x{it.Cantidad} {it.PrecioUnitario:C} = {it.Total:C}");
                    }
                }
            }
            break;

        default:
            Console.WriteLine("Opción inválida.");
            break;
    }
}
