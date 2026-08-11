using System.Text.Json;

namespace TechStoreApp.Models;

/// <summary>
/// El diagrama solo indica "-productos" dentro de Venta, sin una clase de detalle.
/// Se agrega esta clase auxiliar (NO estaba en el diagrama original) para poder
/// guardar la cantidad y el precio de cada producto en el momento de la venta,
/// lo cual es necesario para que calcularSubtotal()/calcularTotal() funcionen.
/// </summary>
public class DetalleVenta
{
    public Producto Producto { get; set; }
    public int Cantidad { get; set; }
    public float PrecioUnitario { get; set; } // precio congelado al momento de la venta

    public DetalleVenta(Producto producto, int cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
        PrecioUnitario = producto.PrecioVenta;
    }

    public float Subtotal => PrecioUnitario * Cantidad;
    public float ImpuestoLinea => Subtotal * Producto.Impuesto;
    public float TotalLinea => Subtotal + ImpuestoLinea;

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
