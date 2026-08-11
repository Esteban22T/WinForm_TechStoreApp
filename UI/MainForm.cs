using System.Drawing;
using TechStoreApp.UI.Controls;

namespace TechStoreApp.UI;

public sealed class MainForm : Form
{
    private readonly AppState _appState = new();

    public MainForm()
    {
        Text = "TechStoreApp - Tienda en línea";
        MinimumSize = new Size(1100, 700);
        Size = new Size(1200, 750);
        StartPosition = FormStartPosition.CenterScreen;

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(BuildTabPage("Productos", new ProductosControl(_appState)));
        tabs.TabPages.Add(BuildTabPage("Clientes", new ClientesControl(_appState)));
        tabs.TabPages.Add(BuildTabPage("Empleados", new UsuariosControl(_appState)));
        tabs.TabPages.Add(BuildTabPage("Ventas", new VentasControl(_appState)));

        var topBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10)
        };

        var demoButton = new Button
        {
            Text = "Cargar datos de demostración",
            AutoSize = true,
            Padding = new Padding(10, 4, 10, 4)
        };
        demoButton.Click += (_, _) => OnLoadDemoDataClick(tabs);

        topBar.Controls.Add(demoButton);

        Controls.Add(tabs);
        Controls.Add(topBar);
    }

    private static TabPage BuildTabPage(string title, Control content)
    {
        var page = new TabPage(title);
        content.Dock = DockStyle.Fill;
        page.Controls.Add(content);
        return page;
    }

    private void OnLoadDemoDataClick(TabControl tabs)
    {
        var result = MessageBox.Show(
            "Esto reemplazará los datos actuales con un conjunto de ejemplo. ¿Continuar?",
            "Cargar datos de demostración",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes) return;

        _appState.LoadDemoData();

        foreach (TabPage page in tabs.TabPages)
        {
            if (page.Controls.Count > 0 && page.Controls[0] is IReferenceDataConsumer consumer)
                consumer.RefreshReferenceData();
        }

        MessageBox.Show("Datos de demostración cargados.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
