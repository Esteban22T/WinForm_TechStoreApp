using System.Text.Json;
using TechStoreApp.Models;

namespace TechStoreApp.Managers;

public class GestionarVenta
{
    private readonly List<Venta> listadoVentas = new();
    private readonly GestionarProducto gestionarProducto;

    public GestionarVenta(GestionarProducto gestionarProducto)
    {
        this.gestionarProducto = gestionarProducto;
    }

    public List<Venta> ListadoVentas => listadoVentas;

    public Venta CrearVenta(int codigo, Cliente cliente, Empleado empleado, List<(Producto producto, int cantidad)> items)
    {
        var venta = new Venta(codigo, cliente, empleado);

        foreach (var (producto, cantidad) in items)
        {
            if (!gestionarProducto.ValidarStock(producto.Codigo, cantidad))
                throw new InvalidOperationException($"Stock insuficiente para '{producto.Nombre}'.");

            venta.AgregarProducto(producto, cantidad);
            gestionarProducto.ActualizarStock(producto.Codigo, cantidad);
        }

        listadoVentas.Add(venta);
        return venta;
    }

    public void Clear()
    {
        listadoVentas.Clear();
    }

    public void GenerarComprobante(Venta venta)
    {
        Console.WriteLine("==== COMPROBANTE DE VENTA ====");
        Console.WriteLine($"Venta N°: {venta.Codigo}");
        Console.WriteLine($"Fecha: {venta.FechaVenta:g}");
        Console.WriteLine($"Cliente: {venta.Cliente.Nombre}");
        Console.WriteLine($"Empleado: {venta.Empleado.Nombre}");
        Console.WriteLine("Productos:");
        foreach (var detalle in venta.Productos)
            Console.WriteLine($"  - {detalle.Producto.Nombre} x{detalle.Cantidad} = {detalle.Subtotal:C}");
        Console.WriteLine($"Subtotal: {venta.CalcularSubtotal():C}");
        Console.WriteLine($"Total (con impuestos): {venta.CalcularTotal():C}");
    }

    public List<Venta> BuscarVentas(int? codigoCliente = null, int? codigoEmpleado = null) =>
        listadoVentas.Where(v =>
            (codigoCliente is null || v.Cliente.Codigo == codigoCliente) &&
            (codigoEmpleado is null || v.Empleado.Codigo == codigoEmpleado)
        ).ToList();

    public void GenerarReporteVentasFecha(DateTime fecha)
    {
        Console.WriteLine($"==== REPORTE: VENTAS DEL {fecha:d} ====");
        var ventasDelDia = listadoVentas.Where(v => v.FechaVenta.Date == fecha.Date);
        foreach (var venta in ventasDelDia)
            Console.WriteLine(venta);
    }

    public void SaveToJson(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(listadoVentas, options));
    }

    public void LoadFromJson(string filePath)
    {
        if (!File.Exists(filePath))
            return;

        var json = File.ReadAllText(filePath);
        var ventas = JsonSerializer.Deserialize<List<Venta>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (ventas is null)
            return;

        listadoVentas.Clear();
        listadoVentas.AddRange(ventas);
    }

}
