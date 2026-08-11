using System.Linq;
using System.Windows.Forms;
using TechStoreApp.Models;
using TechStoreApp.UI;
using System.Collections.Generic;

namespace TechStoreApp.UI.Controls;

public sealed class VentasControl : UserControl, IReferenceDataConsumer
{
    private readonly AppState _appState;
    private readonly ErrorProvider _errorProvider = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly ComboBox _cmbClientes = new();
    private readonly ComboBox _cmbEmpleados = new();
    private readonly ComboBox _cmbProductos = new();
    private readonly NumericUpDown _numCantidad = new() { Minimum = 1, Maximum = 100, Value = 1 };
    private readonly Label _lblTotal = new() { Text = "Total: $0.00", AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold), Margin = new Padding(10) };
    
    private readonly System.ComponentModel.BindingList<ItemCarrito> _carritoTemporal = new();

    private readonly DataGridView _gridCarrito = new()
    {
        Height = 150,
        Dock = DockStyle.Top,
        AutoGenerateColumns = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = true,
        ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    private readonly DataGridView _gridVentas = new()
    {
        Dock = DockStyle.Fill,
        AutoGenerateColumns = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    private class ItemCarrito
    {
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }
        public float PrecioUnitario => Producto.PrecioVenta;
        public float Subtotal => Producto.PrecioVenta * Cantidad;
        public string NombreProducto => Producto.Nombre;

        public ItemCarrito(Producto producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
        }
    }

    public VentasControl(AppState appState)
    {
        _appState = appState;
        Dock = DockStyle.Fill;
        AutoScroll = true;

        var formPanel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10), ColumnCount = 2 };
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(formPanel, "Cliente:", _cmbClientes);
        AddRow(formPanel, "Empleado:", _cmbEmpleados);
        AddRow(formPanel, "Producto:", _cmbProductos);
        AddRow(formPanel, "Cantidad:", _numCantidad);

        var buttonBarCarrito = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10) };
        var btnAgregarAlCarrito = new Button { Text = "Agregar al carrito", AutoSize = true, Padding = new Padding(8) };
        btnAgregarAlCarrito.Click += (_, _) => OnAddToCartClick();
        buttonBarCarrito.Controls.Add(btnAgregarAlCarrito);

        var buttonBarVenta = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10) };
        var btnConfirmarVenta = new Button { Text = "Confirmar venta", AutoSize = true, Padding = new Padding(8) };
        var btnRefrescar = new Button { Text = "Refrescar historial", AutoSize = true, Padding = new Padding(8) };
        var btnLimpiarCarrito = new Button { Text = "Limpiar carrito", AutoSize = true, Padding = new Padding(8) };
        btnConfirmarVenta.Click += (_, _) => OnCreateSaleClick();
        btnRefrescar.Click += (_, _) => RefreshReferenceData();
        btnLimpiarCarrito.Click += (_, _) => ClearCarrito();
        buttonBarVenta.Controls.Add(btnConfirmarVenta);
        buttonBarVenta.Controls.Add(btnLimpiarCarrito);
        buttonBarVenta.Controls.Add(btnRefrescar);
        buttonBarVenta.Controls.Add(_lblTotal);

        BuildGridColumns();
        _gridCarrito.DataSource = _carritoTemporal;
        _carritoTemporal.ListChanged += (_, _) => UpdateTotal();
        
        _gridVentas.DataSource = _appState.Ventas;
        _gridVentas.CellFormatting += Grid_CellFormatting;

        Controls.Add(_gridVentas);
        Controls.Add(buttonBarVenta);
        Controls.Add(_gridCarrito);
        Controls.Add(buttonBarCarrito);
        Controls.Add(formPanel);

        RefreshReferenceData();
    }

    private static void AddRow(TableLayoutPanel panel, string label, Control control)
    {
        panel.RowCount += 1;
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 8, 0) }, 0, panel.RowCount - 1);
        panel.Controls.Add(control, 1, panel.RowCount - 1);
    }

    private void BuildGridColumns()
    {
        _gridCarrito.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProd", DataPropertyName = nameof(ItemCarrito.NombreProducto), HeaderText = "Producto", Width = 180 });
        _gridCarrito.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCant", DataPropertyName = nameof(ItemCarrito.Cantidad), HeaderText = "Cantidad", Width = 70 });
        _gridCarrito.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrec", DataPropertyName = nameof(ItemCarrito.PrecioUnitario), HeaderText = "Precio Un.", Width = 100 });
        _gridCarrito.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSubt", DataPropertyName = nameof(ItemCarrito.Subtotal), HeaderText = "Subtotal", Width = 100 });
        _gridCarrito.Columns["colPrec"].DefaultCellStyle.Format = "C2";
        _gridCarrito.Columns["colSubt"].DefaultCellStyle.Format = "C2";

        _gridVentas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCodigo", DataPropertyName = nameof(Venta.Codigo), HeaderText = "Venta", Width = 70 });
        _gridVentas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCliente", HeaderText = "Cliente", Width = 180 });
        _gridVentas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEmpleado", HeaderText = "Empleado", Width = 180 });
        _gridVentas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", DataPropertyName = nameof(Venta.FechaVenta), HeaderText = "Fecha", Width = 160 });
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (_gridVentas.Rows[e.RowIndex].DataBoundItem is not Venta venta) return;

        switch (_gridVentas.Columns[e.ColumnIndex].Name)
        {
            case "colCliente":
                e.Value = venta.Cliente?.Nombre ?? "-";
                e.FormattingApplied = true;
                break;
            case "colEmpleado":
                e.Value = venta.Empleado?.Nombre ?? "-";
                e.FormattingApplied = true;
                break;
        }
    }

    private bool ValidateAddToCart()
    {
        bool isValid = true;
        _errorProvider.Clear();

        if (_cmbProductos.SelectedItem is not Producto producto)
        {
            _errorProvider.SetError(_cmbProductos, "Debe seleccionar un producto.");
            return false;
        }

        if (_numCantidad.Value <= 0)
        {
            _errorProvider.SetError(_numCantidad, "La cantidad debe ser mayor a cero.");
            isValid = false;
        }

        int cantidadPrevia = _carritoTemporal.Where(c => c.Producto.Codigo == producto.Codigo).Sum(c => c.Cantidad);
        int cantidadSolicitada = (int)_numCantidad.Value + cantidadPrevia;

        if (!_appState.ProductoManager.ValidarStock(producto.Codigo, cantidadSolicitada))
        {
            _errorProvider.SetError(_numCantidad, "No hay stock suficiente para esta cantidad.");
            isValid = false;
        }

        return isValid;
    }

    private void OnAddToCartClick()
    {
        if (!ValidateAddToCart()) return;

        var producto = (Producto)_cmbProductos.SelectedItem!;
        var cantidad = (int)_numCantidad.Value;

        var itemExistente = _carritoTemporal.FirstOrDefault(c => c.Producto.Codigo == producto.Codigo);
        if (itemExistente != null)
        {
            itemExistente.Cantidad += cantidad;
            var index = _carritoTemporal.IndexOf(itemExistente);
            _carritoTemporal.ResetItem(index);
        }
        else
        {
            _carritoTemporal.Add(new ItemCarrito(producto, cantidad));
        }
    }

    private bool ValidateConfirmSale()
    {
        bool isValid = true;
        _errorProvider.Clear();

        if (_cmbClientes.SelectedItem is null)
        {
            _errorProvider.SetError(_cmbClientes, "Debe seleccionar un cliente.");
            isValid = false;
        }

        if (_cmbEmpleados.SelectedItem is null)
        {
            _errorProvider.SetError(_cmbEmpleados, "Debe seleccionar un empleado.");
            isValid = false;
        }

        if (_carritoTemporal.Count == 0)
        {
            MessageBox.Show("El carrito está vacío. Agregue productos antes de confirmar.", "Carrito vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            isValid = false;
        }

        return isValid;
    }

    private void OnCreateSaleClick()
    {
        if (!ValidateConfirmSale()) return;

        try
        {
            var cliente = (Cliente)_cmbClientes.SelectedItem!;
            var empleado = (Empleado)_cmbEmpleados.SelectedItem!;

            var codigoVenta = 500 + _appState.Ventas.Count;
            var items = _carritoTemporal.Select(c => (c.Producto, c.Cantidad)).ToList();

            _appState.VentaManager.CrearVenta(codigoVenta, cliente, empleado, items);

            _appState.RefreshFromManagers();
            RefreshReferenceData();
            ClearCarrito();
            MessageBox.Show("Venta registrada correctamente.", "Venta creada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "No se pudo crear la venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateTotal()
    {
        float total = _carritoTemporal.Sum(c => c.Subtotal);
        _lblTotal.Text = $"Total: {total:C2}";
    }

    private void ClearCarrito()
    {
        _carritoTemporal.Clear();
    }

    public void RefreshReferenceData()
    {
        _cmbClientes.Items.Clear();
        foreach (var cliente in _appState.Clientes)
            _cmbClientes.Items.Add(cliente);

        _cmbEmpleados.Items.Clear();
        foreach (var empleado in _appState.Empleados)
            _cmbEmpleados.Items.Add(empleado);

        _cmbProductos.Items.Clear();
        foreach (var producto in _appState.Productos)
            _cmbProductos.Items.Add(producto);

        if (_cmbClientes.Items.Count > 0 && _cmbClientes.SelectedIndex < 0)
            _cmbClientes.SelectedIndex = 0;

        if (_cmbEmpleados.Items.Count > 0 && _cmbEmpleados.SelectedIndex < 0)
            _cmbEmpleados.SelectedIndex = 0;

        if (_cmbProductos.Items.Count > 0 && _cmbProductos.SelectedIndex < 0)
            _cmbProductos.SelectedIndex = 0;

        _gridVentas.Refresh();
    }
}
