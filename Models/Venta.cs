using System.Text.Json;

namespace TechStoreApp.Models;

public class Venta
{
    public int Codigo { get; set; }
    public Cliente Cliente { get; set; }
    public List<DetalleVenta> Productos { get; set; } = new();
    public DateTime FechaVenta { get; set; }
    public Empleado Empleado { get; set; }

    public Venta(int codigo, Cliente cliente, Empleado empleado)
    {
        Codigo = codigo;
        Cliente = cliente;
        Empleado = empleado;
        FechaVenta = DateTime.Now;
    }

    public void AgregarProducto(Producto producto, int cantidad)
    {
        Productos.Add(new DetalleVenta(producto, cantidad));
    }

    /// <summary>Suma de subtotales de cada linea, sin impuestos.</summary>
    public float CalcularSubtotal() => Productos.Sum(d => d.Subtotal);

    /// <summary>Subtotal + impuestos de cada linea.</summary>
    public float CalcularTotal() => Productos.Sum(d => d.TotalLinea);

    public override string ToString() =>
        $"Venta #{Codigo} - Cliente: {Cliente.Nombre} - Empleado: {Empleado.Nombre} - Fecha: {FechaVenta:g} - Total: {CalcularTotal():C}";

    public void SaveToJson(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(this, options));
    }

}
