using System.Text.Json;

namespace TechStoreApp.Models;

public class Administrador : Usuario
{
    public Administrador() { }

    public Administrador(int codigo, string nombre, string correo, string claveSinCifrar)
        : base(codigo, nombre, correo, claveSinCifrar)
    {
    }

    public void MostrarPanelAdmin()
    {
        Console.WriteLine("==== PANEL DE ADMINISTRADOR ====");
        Console.WriteLine($"Bienvenido, {Nombre}. Tienes acceso completo al sistema:");
        Console.WriteLine(" - Gestion de productos");
        Console.WriteLine(" - Gestion de clientes");
        Console.WriteLine(" - Gestion de ventas");
        Console.WriteLine(" - Gestion de usuarios");
        Console.WriteLine(" - Reportes generales");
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
