using TechStoreApp.Models;
using TechStoreApp.UI;

namespace TechStoreApp.UI.Controls;

public sealed class ClientesControl : UserControl, IReferenceDataConsumer
{
    private readonly AppState _appState;
    private readonly ErrorProvider _errorProvider = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly TextBox _txtCodigo = new();
    private readonly TextBox _txtNombre = new();
    private readonly TextBox _txtCorreo = new();
    private readonly TextBox _txtClave = new();
    private readonly TextBox _txtDireccion = new();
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

    public ClientesControl(AppState appState)
    {
        _appState = appState;
        Dock = DockStyle.Fill;
        AutoScroll = true;

        var formPanel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10), ColumnCount = 2 };
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(formPanel, "Código:", _txtCodigo);
        AddRow(formPanel, "Nombre:", _txtNombre);
        AddRow(formPanel, "Correo:", _txtCorreo);
        AddRow(formPanel, "Clave:", _txtClave);
        AddRow(formPanel, "Dirección:", _txtDireccion);

        var buttonBar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10), AutoSizeMode = AutoSizeMode.GrowAndShrink };
        var btnAgregar = new Button { Text = "Agregar cliente", AutoSize = true, Padding = new Padding(8) };
        var btnLimpiar = new Button { Text = "Limpiar campos", AutoSize = true, Padding = new Padding(8) };
        btnAgregar.Click += (_, _) => OnAddClick();
        btnLimpiar.Click += (_, _) => ClearFields();
        buttonBar.Controls.Add(btnAgregar);
        buttonBar.Controls.Add(btnLimpiar);

        BuildGridColumns();
        _grid.DataSource = _appState.Clientes;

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
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCodigo", DataPropertyName = nameof(Cliente.Codigo), HeaderText = "Código", Width = 70 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNombre", DataPropertyName = nameof(Cliente.Nombre), HeaderText = "Nombre", Width = 180 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCorreo", DataPropertyName = nameof(Cliente.Correo), HeaderText = "Correo", Width = 180 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDireccion", DataPropertyName = nameof(Cliente.Direccion), HeaderText = "Dirección", Width = 220 });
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

        if (string.IsNullOrWhiteSpace(_txtCorreo.Text))
        {
            _errorProvider.SetError(_txtCorreo, "El correo es requerido.");
            isValid = false;
        }
        else if (!System.Text.RegularExpressions.Regex.IsMatch(_txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            _errorProvider.SetError(_txtCorreo, "El formato del correo no es válido.");
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtClave.Text))
        {
            _errorProvider.SetError(_txtClave, "La clave es requerida.");
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtDireccion.Text))
        {
            _errorProvider.SetError(_txtDireccion, "La dirección es requerida.");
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
            _appState.ClienteManager.CrearCliente(
                codigo,
                _txtNombre.Text.Trim(),
                _txtCorreo.Text.Trim(),
                _txtClave.Text.Trim(),
                _txtDireccion.Text.Trim());

            _appState.RefreshFromManagers();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "No se pudo crear el cliente", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFields()
    {
        _txtCodigo.Clear();
        _txtNombre.Clear();
        _txtCorreo.Clear();
        _txtClave.Clear();
        _txtDireccion.Clear();
        _errorProvider.Clear();
    }

    public void RefreshReferenceData()
    {
        _grid.Refresh();
    }
}
