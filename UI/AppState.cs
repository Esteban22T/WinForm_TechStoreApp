using System.ComponentModel;
using TechStoreApp.Managers;
using TechStoreApp.Models;

namespace TechStoreApp.UI;

public sealed class AppState
{
    private readonly string _outputFolder = GetOutputFolder();

    public BindingList<Producto> Productos { get; } = new();
    public BindingList<Cliente> Clientes { get; } = new();
    public BindingList<Empleado> Empleados { get; } = new();
    public BindingList<Administrador> Administradores { get; } = new();
    public BindingList<Usuario> Usuarios { get; } = new();
    public BindingList<Venta> Ventas { get; } = new();

    public GestionarProducto ProductoManager { get; }
    public GestionarCliente ClienteManager { get; }
    public GestionarVenta VentaManager { get; }

    public AppState()
    {
        ProductoManager = new GestionarProducto();
        ClienteManager = new GestionarCliente();
        VentaManager = new GestionarVenta(ProductoManager);

        var productosPath = Path.Combine(_outputFolder, "productos.json");
        var clientesPath = Path.Combine(_outputFolder, "clientes.json");
        var empleadoPath = Path.Combine(_outputFolder, "empleado.json");
        var adminPath = Path.Combine(_outputFolder, "admin.json");
        var ventasPath = Path.Combine(_outputFolder, "ventas.json");

        if (File.Exists(productosPath) || File.Exists(clientesPath) || File.Exists(empleadoPath) || File.Exists(adminPath) || File.Exists(ventasPath))
        {
            LoadFromJson();
        }
        else
        {
            LoadDemoData();
        }
    }

    public void Clear()
    {
        Productos.Clear();
        Clientes.Clear();
        Empleados.Clear();
        Administradores.Clear();
        Usuarios.Clear();
        Ventas.Clear();
    }

    public void LoadDemoData()
    {
        Clear();

        ProductoManager.Clear();
        ClienteManager.Clear();
        VentaManager.Clear();

        ProductoManager.CrearProducto(101, "Mouse inalámbrico", "Periféricos", "Mouse óptico", 45000f, 25, 10, 0.19f);
        ProductoManager.CrearProducto(102, "Teclado mecánico", "Periféricos", "Teclado RGB", 120000f, 15, 5, 0.19f);
        ProductoManager.CrearProducto(103, "Monitor 24\"", "Pantallas", "Monitor Full HD", 250000f, 8, 3, 0.19f);

        ClienteManager.CrearCliente(201, "Laura Gómez", "laura@techstore.com", "cliente123", "Calle 45 #12-34");
        ClienteManager.CrearCliente(202, "Juan Pérez", "juan@techstore.com", "cliente456", "Carrera 10 #5-67");

        var empleado = new Empleado(301, "Carlos Ruiz", "carlos@techstore.com", "empleado123");
        var admin = new Administrador(401, "Ana Torres", "ana@techstore.com", "admin123");

        Empleados.Add(empleado);
        Administradores.Add(admin);
        Usuarios.Add(empleado);
        Usuarios.Add(admin);

        RefreshFromManagers();

        var clienteDemo = Clientes.FirstOrDefault();
        var productoDemo = Productos.FirstOrDefault();
        if (clienteDemo is not null && productoDemo is not null)
        {
            VentaManager.CrearVenta(501, clienteDemo, empleado, new List<(Producto producto, int cantidad)>
            {
                (productoDemo, 1)
            });
        }

        RefreshFromManagers();
    }

    public void RefreshFromManagers()
    {
        Productos.Clear();
        foreach (var producto in ProductoManager.ListarProductos())
            Productos.Add(producto);

        Clientes.Clear();
        foreach (var cliente in ClienteManager.ListarClientes())
            Clientes.Add(cliente);

        Ventas.Clear();
        foreach (var venta in VentaManager.ListadoVentas)
            Ventas.Add(venta);

        Usuarios.Clear();
        foreach (var empleado in Empleados)
            Usuarios.Add(empleado);
        foreach (var administrador in Administradores)
            Usuarios.Add(administrador);

        SaveToJson();
    }

    private static string GetOutputFolder()
    {
        var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        var current = baseDirectory;

        for (int i = 0; i < 6; i++)
        {
            if (File.Exists(Path.Combine(current, "TechStoreApp.csproj")) &&
                Directory.Exists(Path.Combine(current, "Models")) &&
                Directory.Exists(Path.Combine(current, "UI")))
            {
                return Path.Combine(current, "output");
            }

            var parent = Path.GetDirectoryName(current);
            if (string.IsNullOrEmpty(parent) || parent == current)
                break;
            current = parent;
        }

        return Path.GetFullPath(Path.Combine(baseDirectory, "output"));
    }

    public void SaveToJson()
    {
        Directory.CreateDirectory(_outputFolder);
        ProductoManager.SaveToJson(Path.Combine(_outputFolder, "productos.json"));
        ClienteManager.SaveToJson(Path.Combine(_outputFolder, "clientes.json"));
        File.WriteAllText(Path.Combine(_outputFolder, "empleado.json"), System.Text.Json.JsonSerializer.Serialize(Empleados, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(_outputFolder, "admin.json"), System.Text.Json.JsonSerializer.Serialize(Administradores, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        VentaManager.SaveToJson(Path.Combine(_outputFolder, "ventas.json"));
    }

    public void LoadFromJson()
    {
        Directory.CreateDirectory(_outputFolder);

        var productosPath = Path.Combine(_outputFolder, "productos.json");
        var clientesPath = Path.Combine(_outputFolder, "clientes.json");
        var empleadoPath = Path.Combine(_outputFolder, "empleado.json");
        var adminPath = Path.Combine(_outputFolder, "admin.json");
        var ventasPath = Path.Combine(_outputFolder, "ventas.json");

        if (File.Exists(productosPath))
            ProductoManager.LoadFromJson(productosPath);

        if (File.Exists(clientesPath))
            ClienteManager.LoadFromJson(clientesPath);

        if (File.Exists(empleadoPath))
        {
            var empleados = System.Text.Json.JsonSerializer.Deserialize<List<Empleado>>(File.ReadAllText(empleadoPath), new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (empleados is not null)
            {
                Empleados.Clear();
                foreach (var empleado in empleados)
                    Empleados.Add(empleado);
            }
        }

        if (File.Exists(adminPath))
        {
            var administradores = System.Text.Json.JsonSerializer.Deserialize<List<Administrador>>(File.ReadAllText(adminPath), new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (administradores is not null)
            {
                Administradores.Clear();
                foreach (var admin in administradores)
                    Administradores.Add(admin);
            }
        }

        if (File.Exists(ventasPath))
            VentaManager.LoadFromJson(ventasPath);

        RefreshFromManagers();
    }
}
