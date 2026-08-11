using System.Text.Json;
using TechStoreApp.Models;

namespace TechStoreApp.Managers;

public class GestionarCliente
{
    private readonly List<Cliente> listadoClientes = new();

    public Cliente CrearCliente(int codigo, string nombre, string correo, string claveSinCifrar, string direccion)
    {
        var cliente = new Cliente(codigo, nombre, correo, claveSinCifrar, direccion);

        if (!cliente.ValidarSetCampos())
            throw new ArgumentException("Los datos del cliente no son validos.");

        listadoClientes.Add(cliente);
        return cliente;
    }

    public void Clear()
    {
        listadoClientes.Clear();
    }

    public List<Cliente> BuscarClientes(string criterio) =>
        listadoClientes.Where(c =>
            c.Activo && (
                c.Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                c.Correo.Contains(criterio, StringComparison.OrdinalIgnoreCase)
            )).ToList();

    public List<Cliente> ListarClientes() => listadoClientes.Where(c => c.Activo).ToList();

    public bool ActualizarClientes(int codigo, string nombre, string correo, string direccion)
    {
        var cliente = listadoClientes.FirstOrDefault(c => c.Codigo == codigo);
        if (cliente is null) return false;

        cliente.Nombre = nombre;
        cliente.Correo = correo;
        cliente.Direccion = direccion;

        if (!cliente.ValidarSetCampos())
            throw new ArgumentException("Los datos actualizados no son validos.");

        return true;
    }

    public bool DesactivarCliente(int codigo)
    {
        var cliente = listadoClientes.FirstOrDefault(c => c.Codigo == codigo);
        if (cliente is null) return false;

        cliente.InactivarUsuario();
        return true;
    }

    public void GenerarReporteClientes()
    {
        Console.WriteLine("==== REPORTE: CLIENTES ====");
        foreach (var cliente in listadoClientes)
            Console.WriteLine(cliente);
    }

    public void SaveToJson(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(listadoClientes, options));
    }

    public void LoadFromJson(string filePath)
    {
        if (!File.Exists(filePath))
            return;

        var json = File.ReadAllText(filePath);
        var clientes = JsonSerializer.Deserialize<List<Cliente>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (clientes is null)
            return;

        listadoClientes.Clear();
        listadoClientes.AddRange(clientes);
    }

}
