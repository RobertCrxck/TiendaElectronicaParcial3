using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
namespace TiendaElectronica.WinForms;

public class FrmInventario : Form
{
    private readonly InventarioService _servicio = new();
    private readonly TextBox txtBuscar = new();
    private readonly CheckBox chkBajo = new() { Text = "Solo stock bajo o agotado", AutoSize = true };
    private readonly Button btnActualizar = new() { Text = "Actualizar" };
    private readonly Label lblResumen = new() { AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
    private readonly DataGridView dgvInventario = Grid();
    private readonly DataGridView dgvKardex = Grid();

    public FrmInventario()
    {
        Text = "Inventario";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(960, 660);
        Construir();
        Load += (s, e) => Ejecutar(CargarInventario);
    }

    private static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private static void Formato(DataGridView grid, string columna, string formato)
    {
        if (grid.Columns.Contains(columna)) grid.Columns[columna]!.DefaultCellStyle.Format = formato;
    }

    private void Construir()
    {
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 90 };
        pnlTop.Controls.Add(new Label { Text = "Buscar (código o nombre):", AutoSize = true, Location = new Point(15, 18) });
        txtBuscar.SetBounds(190, 14, 250, 28);
        chkBajo.Location = new Point(460, 17);
        btnActualizar.SetBounds(680, 11, 120, 32);
        lblResumen.Location = new Point(15, 58);
        pnlTop.Controls.Add(txtBuscar);
        pnlTop.Controls.Add(chkBajo);
        pnlTop.Controls.Add(btnActualizar);
        pnlTop.Controls.Add(lblResumen);

        var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        tabla.Controls.Add(dgvInventario, 0, 0);
        tabla.Controls.Add(new Label
        {
            Text = "Movimientos (kardex) del producto seleccionado",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        }, 0, 1);
        tabla.Controls.Add(dgvKardex, 0, 2);

        Controls.Add(tabla);
        Controls.Add(pnlTop);

        btnActualizar.Click += (s, e) => Ejecutar(CargarInventario);
        chkBajo.CheckedChanged += (s, e) => Ejecutar(CargarInventario);
        txtBuscar.TextChanged += (s, e) => Ejecutar(CargarInventario);
        dgvInventario.SelectionChanged += (s, e) => Ejecutar(CargarKardex);
        dgvInventario.DataBindingComplete += (s, e) => ColorearFilas();
    }

    private void CargarInventario()
    {
        var lista = _servicio.Listar(txtBuscar.Text, chkBajo.Checked);
        dgvInventario.DataSource = lista;
        dgvInventario.Columns["IdProducto"]!.Visible = false;
        Formato(dgvInventario, "Precio", "C2");
        Formato(dgvInventario, "Valor", "C2");

        lblResumen.Text = $"Productos: {lista.Count}   |   Unidades en existencia: {lista.Sum(i => i.Stock)}   |   Valor del inventario: {lista.Sum(i => i.Valor):C2}";
        CargarKardex();
    }

    private void CargarKardex()
    {
        if (dgvInventario.CurrentRow?.DataBoundItem is not InventarioVista item)
        {
            dgvKardex.DataSource = null;
            return;
        }
        dgvKardex.DataSource = _servicio.Kardex(item.IdProducto);
        Formato(dgvKardex, "Fecha", "dd/MM/yyyy HH:mm");
        Formato(dgvKardex, "PrecioUnitario", "C2");
    }

    private void ColorearFilas()
    {
        foreach (DataGridViewRow fila in dgvInventario.Rows)
        {
            var estado = fila.Cells["Estado"].Value?.ToString();
            fila.DefaultCellStyle.ForeColor = Color.Black;
            fila.DefaultCellStyle.BackColor = estado switch
            {
                "Agotado" => Color.MistyRose,
                "Stock bajo" => Color.LemonChiffon,
                _ => Color.White
            };
        }
    }

    private void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ocurrió un error: " + (ex.InnerException?.Message ?? ex.Message),
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
