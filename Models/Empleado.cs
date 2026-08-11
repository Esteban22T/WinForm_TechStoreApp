using System.Text.Json;

namespace TechStoreApp.Models;

public class Empleado : Usuario
{
    public Empleado() { }

    public Empleado(int codigo, string nombre, string correo, string claveSinCifrar)
        : base(codigo, nombre, correo, claveSinCifrar)
    {
    }

    public void MostrarPanelEmpleado()
    {
        Console.WriteLine("==== PANEL DE EMPLEADO ====");
        Console.WriteLine($"Bienvenido, {Nombre}. Puedes:");
        Console.WriteLine(" - Registrar ventas");
        Console.WriteLine(" - Consultar productos");
        Console.WriteLine(" - Consultar clientes");
    }

    public override void SaveToJson(string filePath)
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
