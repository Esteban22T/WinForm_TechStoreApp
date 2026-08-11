using System.Text.Json;

namespace TechStoreApp.Models;

public class Producto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; }
    public string Categoria { get; set; }
    public string Descripcion { get; set; }
    public float PrecioVenta { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public bool Activo { get; set; } = true;
    public float Impuesto { get; set; } // porcentaje, ej: 0.19f = 19%

    public Producto(int codigo, string nombre, string categoria, string descripcion,
                     float precioVenta, int stockActual, int stockMinimo, float impuesto)
    {
        Codigo = codigo;
        Nombre = nombre;
        Categoria = categoria;
        Descripcion = descripcion;
        PrecioVenta = precioVenta;
        StockActual = stockActual;
        StockMinimo = stockMinimo;
        Impuesto = impuesto;
    }

    public bool ValidarSetCampos()
    {
        if (string.IsNullOrWhiteSpace(Nombre)) return false;
        if (string.IsNullOrWhiteSpace(Categoria)) return false;
        if (PrecioVenta <= 0) return false;
        if (StockActual < 0 || StockMinimo < 0) return false;
        if (Impuesto < 0) return false;
        return true;
    }

    public override string ToString() =>
        $"[{Codigo}] {Nombre} - {Categoria} | Precio: {PrecioVenta:C} | Stock: {StockActual} | {(Activo ? "Activo" : "Inactivo")}";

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
