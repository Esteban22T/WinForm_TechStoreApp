using System.ComponentModel;
using TechStoreApp.Models;
using TechStoreApp.UI;

namespace TechStoreApp.UI.Controls;

public sealed class ProductosControl : UserControl, IReferenceDataConsumer
{
    private readonly AppState _appState;
    private readonly ErrorProvider _errorProvider = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly TextBox _txtCodigo = new();
    private readonly TextBox _txtNombre = new();
    private readonly TextBox _txtCategoria = new();
    private readonly TextBox _txtDescripcion = new();
    private readonly NumericUpDown _numPrecio = new() { Minimum = 0, Maximum = 10000000, DecimalPlaces = 2, Increment = 1000, Value = 10000 };
    private readonly NumericUpDown _numStock = new() { Minimum = 0, Maximum = 10000, Value = 10 };
    private readonly NumericUpDown _numStockMinimo = new() { Minimum = 0, Maximum = 10000, Value = 5 };
    private readonly NumericUpDown _numImpuesto = new() { Minimum = 0, Maximum = 1, DecimalPlaces = 2, Increment = 0.01m, Value = 0.19m };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        AutoGenerateColumns = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    public ProductosControl(AppState appState)
    {
        _appState = appState;
        Dock = DockStyle.Fill;
        AutoScroll = true;

        var formPanel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10), ColumnCount = 2 };
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(formPanel, "Código:", _txtCodigo);
        AddRow(formPanel, "Nombre:", _txtNombre);
        AddRow(formPanel, "Categoría:", _txtCategoria);
        AddRow(formPanel, "Descripción:", _txtDescripcion);
        AddRow(formPanel, "Precio:", _numPrecio);
        AddRow(formPanel, "Stock actual:", _numStock);
        AddRow(formPanel, "Stock mínimo:", _numStockMinimo);
        AddRow(formPanel, "Impuesto:", _numImpuesto);

        var buttonBar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10), AutoSizeMode = AutoSizeMode.GrowAndShrink };
        var btnAgregar = new Button { Text = "Agregar producto", AutoSize = true, Padding = new Padding(8) };
        var btnLimpiar = new Button { Text = "Limpiar campos", AutoSize = true, Padding = new Padding(8) };
        btnAgregar.Click += (_, _) => OnAddClick();
        btnLimpiar.Click += (_, _) => ClearFields();
        buttonBar.Controls.Add(btnAgregar);
        buttonBar.Controls.Add(btnLimpiar);

        BuildGridColumns();
        _grid.DataSource = _appState.Productos;

        Controls.Add(_grid);
        Controls.Add(buttonBar);
        Controls.Add(formPanel);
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
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCodigo", DataPropertyName = nameof(Producto.Codigo), HeaderText = "Código", Width = 70 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNombre", DataPropertyName = nameof(Producto.Nombre), HeaderText = "Nombre", Width = 180 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCategoria", DataPropertyName = nameof(Producto.Categoria), HeaderText = "Categoría", Width = 120 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrecio", DataPropertyName = nameof(Producto.PrecioVenta), HeaderText = "Precio", Width = 100 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStock", DataPropertyName = nameof(Producto.StockActual), HeaderText = "Stock restante", Width = 100 });
    }

    private bool ValidateFields()
    {
        bool isValid = true;
        _errorProvider.Clear();

        if (string.IsNullOrWhiteSpace(_txtCodigo.Text))
        {
            _errorProvider.SetError(_txtCodigo, "El código es requerido.");
            isValid = false;
        }
        else if (!int.TryParse(_txtCodigo.Text, out _))
        {
            _errorProvider.SetError(_txtCodigo, "El código debe ser un número entero.");
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtNombre.Text))
        {
            _errorProvider.SetError(_txtNombre, "El nombre es requerido.");
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtCategoria.Text))
        {
            _errorProvider.SetError(_txtCategoria, "La categoría es requerida.");
            isValid = false;
        }

        return isValid;
    }

    private void OnAddClick()
    {
        if (!ValidateFields()) return;

        try
        {
            var codigo = int.Parse(_txtCodigo.Text);
            _appState.ProductoManager.CrearProducto(
                codigo,
                _txtNombre.Text.Trim(),
                _txtCategoria.Text.Trim(),
                _txtDescripcion.Text.Trim(),
                (float)_numPrecio.Value,
                (int)_numStock.Value,
                (int)_numStockMinimo.Value,
                (float)_numImpuesto.Value);

            _appState.RefreshFromManagers();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "No se pudo crear el producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFields()
    {
        _txtCodigo.Clear();
        _txtNombre.Clear();
        _txtCategoria.Clear();
        _txtDescripcion.Clear();
        _numPrecio.Value = 10000;
        _numStock.Value = 10;
        _numStockMinimo.Value = 5;
        _numImpuesto.Value = 0.19m;
        _errorProvider.Clear();
    }

    public void RefreshReferenceData()
    {
        _grid.Refresh();
    }
}
