using System.Text.Json;
namespace TechStoreApp.Models;

/// <summary>
/// NOTA: en el diagrama, Cliente solo muestra el atributo "direccion" y los metodos
/// validarSetCampos()/mostrarPanelCliente() -sin repetir codigo/nombre/correo/clave-,
/// igual que Administrador y Empleado. Por eso se modela heredando de Usuario.
/// Si en tu diagrama original Cliente NO hereda de Usuario, avisame y lo separo
/// en una clase independiente con sus propios atributos.
/// </summary>
public class Cliente : Usuario
{
    public string Direccion { get; set; }

    public Cliente() { }

    public Cliente(int codigo, string nombre, string correo, string claveSinCifrar, string direccion)
        : base(codigo, nombre, correo, claveSinCifrar)
    {
        Direccion = direccion;
    }

    public bool ValidarSetCampos()
    {
        if (string.IsNullOrWhiteSpace(Nombre)) return false;
        if (string.IsNullOrWhiteSpace(Correo) || !Correo.Contains('@')) return false;
        if (string.IsNullOrWhiteSpace(Direccion)) return false;
        return true;
    }

    public void MostrarPanelCliente()
    {
        Console.WriteLine("==== PANEL DE CLIENTE ====");
        Console.WriteLine($"Hola, {Nombre}. Direccion registrada: {Direccion}");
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
