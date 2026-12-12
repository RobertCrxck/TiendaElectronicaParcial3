namespace TiendaElectronica.WinForms;

// Plantilla base para todos los CRUD: campos de entrada, botones y DataGridView.
public class FrmCrudBase : Form
{
    protected GroupBox grpDatos = new();
    protected TableLayoutPanel tblCampos = new();
    protected Button btnGuardar = new();
    protected Button btnEditar = new();
    protected Button btnEliminar = new();
    protected Button btnLimpiar = new();
    protected DataGridView dgvDatos = new();

    // Id del registro seleccionado en la tabla (null = registro nuevo)
    protected int? idSeleccionado;

    public FrmCrudBase()
    {
        ConstruirInterfaz();
    }

    private void ConstruirInterfaz()
    {
        Text = "Gestión de datos";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(820, 540);

        grpDatos.Text = "Datos";
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Height = 200;
        grpDatos.Padding = new Padding(10);

        tblCampos.Dock = DockStyle.Fill;
        tblCampos.ColumnCount = 2;
        tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        tblCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        grpDatos.Controls.Add(tblCampos);

        var pnlBotones = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            Padding = new Padding(10, 8, 0, 0)
        };

        ConfigurarBoton(btnGuardar, "Guardar", (s, e) => BtnGuardar_Click(s, e));
        ConfigurarBoton(btnEditar, "Editar", (s, e) => BtnEditar_Click(s, e));
        ConfigurarBoton(btnEliminar, "Eliminar", (s, e) => BtnEliminar_Click(s, e));
        ConfigurarBoton(btnLimpiar, "Limpiar", (s, e) => BtnLimpiar_Click(s, e));
        pnlBotones.Controls.AddRange(new Control[] { btnGuardar, btnEditar, btnEliminar, btnLimpiar });

        dgvDatos.Dock = DockStyle.Fill;
        dgvDatos.ReadOnly = true;
        dgvDatos.AllowUserToAddRows = false;
        dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDatos.MultiSelect = false;
        dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDatos.CellClick += (s, e) => DgvDatos_CellClick(s, e);

        // El control con Dock.Fill se agrega primero
        Controls.Add(dgvDatos);
        Controls.Add(pnlBotones);
        Controls.Add(grpDatos);
    }

    protected void AgregarCampo(string etiqueta, Control control)
    {
        int fila = tblCampos.RowCount++;
        tblCampos.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        tblCampos.Controls.Add(new Label { Text = etiqueta, AutoSize = true, Anchor = AnchorStyles.Left }, 0, fila);
        control.Dock = DockStyle.Fill;
        tblCampos.Controls.Add(control, 1, fila);
    }

    private static void ConfigurarBoton(Button btn, string texto, EventHandler handler)
    {
        btn.Text = texto;
        btn.Size = new Size(100, 32);
        btn.Click += handler;
    }

    // Ejecuta una acción y muestra los errores de forma amigable
    protected void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ocurrió un error: " + (ex.InnerException?.Message ?? ex.Message),
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected bool Confirmar(string mensaje) =>
        MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    protected void Info(string mensaje) =>
        MessageBox.Show(mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

    // Limpia todos los campos de entrada y deja el formulario listo para un registro nuevo
    protected virtual void LimpiarCampos()
    {
        idSeleccionado = null;
        foreach (Control c in tblCampos.Controls)
        {
            switch (c)
            {
                case TextBox txt: txt.Clear(); break;
                case NumericUpDown num: num.Value = num.Minimum; break;
                case ComboBox cbo: cbo.SelectedIndex = -1; break;
            }
        }
        dgvDatos.ClearSelection();
    }

    // Los formularios concretos sobrescriben estos métodos
    protected virtual void BtnGuardar_Click(object? sender, EventArgs e) { }
    protected virtual void BtnEditar_Click(object? sender, EventArgs e) { }
    protected virtual void BtnEliminar_Click(object? sender, EventArgs e) { }
    protected virtual void BtnLimpiar_Click(object? sender, EventArgs e) => LimpiarCampos();
    protected virtual void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e) { }
}
