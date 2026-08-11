using TechStoreApp.UI;

namespace TechStoreApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

// using TechStoreApp.Managers;
// using TechStoreApp.Models;

// var gestionarProducto = new GestionarProducto();
// var gestionarCliente = new GestionarCliente();
// var gestionarVenta = new GestionarVenta(gestionarProducto);

// // ---- Usuarios del sistema (herencia: Administrador y Empleado heredan de Usuario) ----
// var admin = new Administrador(1, "Ana Torres", "ana.torres@techstore.com", "admin123");
// var empleado = new Empleado(2, "Carlos Ruiz", "carlos.ruiz@techstore.com", "empleado123");

// admin.MostrarPanelAdmin();
// Console.WriteLine();
// empleado.MostrarPanelEmpleado();
// Console.WriteLine();

// // ---- Productos ----
// var mouse = gestionarProducto.CrearProducto(101, "Mouse inalambrico", "Perifericos",
//     "Mouse optico inalambrico", 45000f, 50, 10, 0.19f);
// var teclado = gestionarProducto.CrearProducto(102, "Teclado mecanico", "Perifericos",
//     "Teclado mecanico RGB", 120000f, 20, 5, 0.19f);

// gestionarProducto.GenerarReporteInventario();
// Console.WriteLine();

// // ---- Cliente (hereda de Usuario, agrega Direccion) ----
// var cliente = gestionarCliente.CrearCliente(201, "Laura Gomez", "laura.gomez@correo.com",
//     "cliente123", "Calle 45 #12-34, Bogota");

// var cliente2 = gestionarCliente.CrearCliente(202, "Juan Perez", "juan.perez@correo.com",
//     "cliente456", "Carrera 10 #5-67, Medellin");
// cliente.MostrarPanelCliente();
// Console.WriteLine();

// // ---- Venta ----
// var venta = gestionarVenta.CrearVenta(301, cliente, empleado,
//     new List<(Producto, int)> { (mouse, 2), (teclado, 1) });

// var venta2 = gestionarVenta.CrearVenta(302, cliente2, empleado,
//     new List<(Producto, int)> { (teclado, 3) });

// gestionarVenta.GenerarComprobante(venta);
// Console.WriteLine();
// cliente2.MostrarPanelCliente();
// Console.WriteLine();
// gestionarVenta.GenerarComprobante(venta2);
// Console.WriteLine();

// gestionarProducto.GenerarReporteInventario();
// Console.WriteLine();
// gestionarProducto.GenerarReporteProductosMasVendidos(gestionarVenta.ListadoVentas);
// Console.WriteLine();
// gestionarVenta.GenerarReporteVentasFecha(DateTime.Now);
// Console.WriteLine();

// // ---- Intento de desactivar un producto que ya tiene una venta asociada ----
// gestionarProducto.DesactivarProducto(mouse.Codigo, gestionarVenta.ListadoVentas);

// Console.WriteLine();


// Console.WriteLine("\n=========================================================");
// Console.WriteLine("    DEMONSTRATION COMPLETED SUCCESSFULLY");
// Console.WriteLine("=========================================================");

// Console.ReadKey();
