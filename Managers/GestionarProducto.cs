using System.Text.Json;
using TechStoreApp.Models;

namespace TechStoreApp.Managers;

public class GestionarProducto
{
    private readonly List<Producto> listadoProductos = new();

    public Producto CrearProducto(int codigo, string nombre, string categoria, string descripcion,
                                   float precioVenta, int stockActual, int stockMinimo, float impuesto)
    {
        var producto = new Producto(codigo, nombre, categoria, descripcion, precioVenta, stockActual, stockMinimo, impuesto);

        if (!producto.ValidarSetCampos())
            throw new ArgumentException("Los datos del producto no son validos.");

        listadoProductos.Add(producto);
        return producto;
    }

    public void Clear()
    {
        listadoProductos.Clear();
    }

    public bool ActualizarProducto(int codigo, string nombre, string categoria, string descripcion,
                                    float precioVenta, int stockMinimo, float impuesto)
    {
        var producto = listadoProductos.FirstOrDefault(p => p.Codigo == codigo);
        if (producto is null) return false;

        producto.Nombre = nombre;
        producto.Categoria = categoria;
        producto.Descripcion = descripcion;
        producto.PrecioVenta = precioVenta;
        producto.StockMinimo = stockMinimo;
        producto.Impuesto = impuesto;

        if (!producto.ValidarSetCampos())
            throw new ArgumentException("Los datos actualizados no son validos.");

        return true;
    }

    public List<Producto> ListarProductos() => listadoProductos.Where(p => p.Activo).ToList();

    public List<Producto> BuscarProductos(string criterio) =>
        listadoProductos.Where(p =>
            p.Activo && (
                p.Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                p.Categoria.Contains(criterio, StringComparison.OrdinalIgnoreCase)
            )).ToList();

    /// <summary>
    /// Busca si el producto tiene ventas asociadas antes de desactivarlo.
    /// Se recibe la lista de ventas como parametro (en vez de una referencia directa
    /// a GestionarVenta) para no crear una dependencia circular entre managers.
    /// </summary>
    public bool ValidarVentaAsociada(int codigoProducto, List<Venta> ventas) =>
        ventas.Any(v => v.Productos.Any(d => d.Producto.Codigo == codigoProducto));

    public bool DesactivarProducto(int codigo, List<Venta> ventas)
    {
        var producto = listadoProductos.FirstOrDefault(p => p.Codigo == codigo);
        if (producto is null) return false;

        if (ValidarVentaAsociada(codigo, ventas))
        {
            Console.WriteLine($"No se puede desactivar '{producto.Nombre}': tiene ventas asociadas.");
            return false;
        }

        producto.Activo = false;
        return true;
    }

    public bool ValidarStock(int codigo, int cantidadRequerida)
    {
        var producto = listadoProductos.FirstOrDefault(p => p.Codigo == codigo);
        return producto is not null && producto.StockActual >= cantidadRequerida;
    }

    public void ActualizarStock(int codigo, int cantidad)
    {
        var producto = listadoProductos.FirstOrDefault(p => p.Codigo == codigo);
        if (producto is null) return;

        producto.StockActual -= cantidad;
        if (producto.StockActual < 0) producto.StockActual = 0;
    }

    public void GenerarReporteProductosMasVendidos(List<Venta> ventas)
    {
        Console.WriteLine("==== REPORTE: PRODUCTOS MAS VENDIDOS ====");

        var ranking = ventas
            .SelectMany(v => v.Productos)
            .GroupBy(d => d.Producto)
            .Select(g => new { Producto = g.Key, CantidadTotal = g.Sum(d => d.Cantidad) })
            .OrderByDescending(x => x.CantidadTotal);

        foreach (var item in ranking)
            Console.WriteLine($"{item.Producto.Nombre}: {item.CantidadTotal} unidades vendidas");
    }

    public void GenerarReporteInventario()
    {
        Console.WriteLine("==== REPORTE: INVENTARIO ====");
        foreach (var producto in listadoProductos)
        {
            string alerta = producto.StockActual <= producto.StockMinimo ? "  <-- STOCK BAJO" : "";
            Console.WriteLine($"{producto}{alerta}");
        }
    }

    public void SaveToJson(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(listadoProductos, options));
    }

    public void LoadFromJson(string filePath)
    {
        if (!File.Exists(filePath))
            return;

        var json = File.ReadAllText(filePath);
        var productos = JsonSerializer.Deserialize<List<Producto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (productos is null)
            return;

        listadoProductos.Clear();
        listadoProductos.AddRange(productos);
    }

}
