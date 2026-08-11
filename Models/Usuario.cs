using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TechStoreApp.Models;

/// <summary>
/// Clase base del diagrama. Administrador, Empleado y Cliente heredan de aqui
/// (los tres comparten codigo, nombre, correo, clave y activo, y solo agregan
/// su propio comportamiento/atributos particulares).
/// </summary>
public abstract class Usuario
{
    public int Codigo { get; set; }
    public string Nombre { get; set; }
    public string Correo { get; set; }
    public bool Activo { get; set; } = true;

    public string ClaveCifrada { get; set; } = string.Empty;

    protected Usuario() { }

    protected Usuario(int codigo, string nombre, string correo, string claveSinCifrar)
    {
        Codigo = codigo;
        Nombre = nombre;
        Correo = correo;
        CifrarClave(claveSinCifrar);
    }

    /// <summary>Cifra (hash SHA-256) y guarda la clave del usuario.</summary>
    public void CifrarClave(string claveTexto)
    {
        using var sha256 = SHA256.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(claveTexto);
        byte[] hash = sha256.ComputeHash(bytes);
        ClaveCifrada = Convert.ToBase64String(hash);
    }

    /// <summary>Valida correo + clave contra lo almacenado, y que el usuario este activo.</summary>
    public bool ValidarAcceso(string correo, string claveIngresada)
    {
        if (!Activo) return false;

        using var sha256 = SHA256.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(claveIngresada);
        byte[] hash = sha256.ComputeHash(bytes);
        string claveCifradaIngresada = Convert.ToBase64String(hash);

        return Correo.Equals(correo, StringComparison.OrdinalIgnoreCase)
               && ClaveCifrada == claveCifradaIngresada;
    }

    public void InactivarUsuario() => Activo = false;

    public override string ToString() =>
        $"[{Codigo}] {Nombre} ({Correo}) - {(Activo ? "Activo" : "Inactivo")}";

    public virtual void SaveToJson(string filePath)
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
