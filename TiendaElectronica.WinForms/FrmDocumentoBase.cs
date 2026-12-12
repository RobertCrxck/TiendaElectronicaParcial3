using System.Collections;
using System.ComponentModel;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public record ItemCombo(int Id, string Texto);

public class LineaVista
{
    public int IdProducto { get; set; }
    public string Producto { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Subtotal => Cantidad * Precio;
}

// Plantilla para formularios maestro-detalle (Ventas y Compras)
public abstract class FrmDocumentoBase : Form
{
    private readonly Usuario _usuarioActual;
    private readonly ProductoService _productos = new();

    private readonly ComboBox cboTercero = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cboProducto = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown nudCantidad = new() { Minimum = 1, Maximum = 100000, Value = 1 };
    private readonly NumericUpDown nudPrecio = new() { DecimalPlaces = 2, Maximum = 99999999, ThousandsSeparator = true };
    private readonly Label lblStock = new() { AutoSize = true, Text = "Stock disponible: -" };
    private readonly Label lblTotal = new() { Dock = DockStyle.Right, Width = 340, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 16, FontStyle.Bold), Text = "Total: $0.00" };
    private readonly Button btnAgregar = new() { Text = "Agregar al detalle" };
    private readonly Button btnQuitar = new() { Text = "Quitar línea" };
    private readonly Button btnGuardar = new();
    private readonly Button btnAnular = new();

    private readonly DataGridView dgvLineas = Grid();
    private readonly DataGridView dgvHistorial = Grid();
    private readonly DataGridView dgvDetalle = Grid();

    private readonly BindingList<LineaVista> _lineas = new();
    private List<ProductoVista> _catalogo = new();

    protected FrmDocumentoBase(Usuario usuario)
    {
        _usuarioActual = usuario;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(940, 620);
    }

    protected Usuario UsuarioActual => _usuarioActual;

    protected abstract string Documento { get; }      // "Venta" / "Compra"
    protected abstract string Tercero { get; }        // "Cliente" / "Proveedor"
    protected abstract bool PrecioEditable { get; }   // compra: sí, venta: no
    protected abstract bool ControlaStock { get; }    // venta: valida existencias
    protected abstract List<ItemCombo> CargarTerceros();
    protected abstract int Registrar(int idTercero, List<LineaDetalle> lineas);
    protected abstract IList ListarHistorial();
    protected abstract IList ListarDetalle(int idDocumento);
    protected abstract void Anular(int idDocumento);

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

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Construir();
        Ejecutar(() =>
        {
            CargarCombosTercero();
            CargarCatalogo();
        });
    }

    // ---------- Construcción de la interfaz ----------
    private void Construir()
    {
        Text = $"{Documento}s";

        var tabs = new TabControl { Dock = DockStyle.Fill };
        var tabNueva = new TabPage($"Nueva {Documento.ToLower()}");
        var tabHistorial = new TabPage($"Historial de {Documento.ToLower()}s");
        tabs.TabPages.Add(tabNueva);
        tabs.TabPages.Add(tabHistorial);
        tabs.SelectedIndexChanged += (s, e) =>
        {
            if (tabs.SelectedTab == tabHistorial) Ejecutar(CargarHistorial);
        };
        Controls.Add(tabs);

        ConstruirNueva(tabNueva);
        ConstruirHistorial(tabHistorial);
    }

    private static Label Etiqueta(string texto, int x, int y) =>
        new() { Text = texto, AutoSize = true, Location = new Point(x, y) };

    private void ConstruirNueva(TabPage tab)
    {
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 130 };
        pnlTop.Controls.Add(Etiqueta(Tercero + ":", 15, 20));
        cboTercero.SetBounds(120, 16, 330, 28);
        pnlTop.Controls.Add(cboTercero);

        pnlTop.Controls.Add(Etiqueta("Producto:", 15, 58));
        cboProducto.SetBounds(120, 54, 330, 28);
        pnlTop.Controls.Add(cboProducto);

        pnlTop.Controls.Add(Etiqueta("Cantidad:", 15, 96));
        nudCantidad.SetBounds(120, 92, 80, 28);
        pnlTop.Controls.Add(nudCantidad);

        pnlTop.Controls.Add(Etiqueta(PrecioEditable ? "Precio compra:" : "Precio:", 225, 96));
        nudPrecio.SetBounds(345, 92, 105, 28);
        nudPrecio.Enabled = PrecioEditable;
        pnlTop.Controls.Add(nudPrecio);

        lblStock.Location = new Point(480, 58);
        pnlTop.Controls.Add(lblStock);
        btnAgregar.SetBounds(480, 88, 160, 34);
        pnlTop.Controls.Add(btnAgregar);

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 62 };
        btnQuitar.SetBounds(15, 13, 140, 36);
        btnGuardar.Text = $"Guardar {Documento.ToLower()}";
        btnGuardar.SetBounds(165, 13, 190, 36);
        pnlBottom.Controls.Add(btnQuitar);
        pnlBottom.Controls.Add(btnGuardar);
        pnlBottom.Controls.Add(lblTotal);

        // Columnas definidas a mano para no depender de la generación automática
        dgvLineas.AutoGenerateColumns = false;
        dgvLineas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Producto", HeaderText = "Producto", Name = "Producto" });
        dgvLineas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cantidad", HeaderText = "Cantidad", Name = "Cantidad" });
        dgvLineas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Precio", HeaderText = PrecioEditable ? "Precio compra" : "Precio unitario", Name = "Precio", DefaultCellStyle = { Format = "C2" } });
        dgvLineas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Subtotal", HeaderText = "Subtotal", Name = "Subtotal", DefaultCellStyle = { Format = "C2" } });
        dgvLineas.DataSource = _lineas;

        // Primero el control que llena, luego los acoplados
        tab.Controls.Add(dgvLineas);
        tab.Controls.Add(pnlBottom);
        tab.Controls.Add(pnlTop);

        cboProducto.SelectedIndexChanged += (s, e) => ActualizarInfoProducto();
        btnAgregar.Click += (s, e) => Ejecutar(AgregarLinea);
        btnQuitar.Click += (s, e) => Ejecutar(QuitarLinea);
        btnGuardar.Click += (s, e) => Ejecutar(GuardarDocumento);
    }

    private void ConstruirHistorial(TabPage tab)
    {
        var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        tabla.Controls.Add(dgvHistorial, 0, 0);
        tabla.Controls.Add(new Label
        {
            Text = $"Detalle de la {Documento.ToLower()} seleccionada",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        }, 0, 1);
        tabla.Controls.Add(dgvDetalle, 0, 2);

        var pnl = new Panel { Dock = DockStyle.Bottom, Height = 54 };
        btnAnular.Text = $"Anular {Documento.ToLower()}";
        btnAnular.SetBounds(15, 9, 200, 36);
        pnl.Controls.Add(btnAnular);

        tab.Controls.Add(tabla);
        tab.Controls.Add(pnl);

        dgvHistorial.SelectionChanged += (s, e) => Ejecutar(MostrarDetalle);
        btnAnular.Click += (s, e) => Ejecutar(AnularSeleccionado);
    }

    // ---------- Datos ----------
    private void CargarCombosTercero()
    {
        cboTercero.DisplayMember = "Texto";
        cboTercero.ValueMember = "Id";
        cboTercero.DataSource = CargarTerceros();
        cboTercero.SelectedIndex = -1;
    }

    private void CargarCatalogo()
    {
        _catalogo = _productos.Listar();
        cboProducto.DisplayMember = "Texto";
        cboProducto.ValueMember = "Id";
        cboProducto.DataSource = _catalogo
            .Select(p => new ItemCombo(p.IdProducto, $"{p.Codigo} - {p.Nombre}"))
            .ToList();
        cboProducto.SelectedIndex = -1;
        ActualizarInfoProducto();
    }

    private ProductoVista? ProductoActual()
    {
        if (cboProducto.SelectedValue is not int id) return null;
        return _catalogo.FirstOrDefault(p => p.IdProducto == id);
    }

    private void ActualizarInfoProducto()
    {
        var producto = ProductoActual();
        lblStock.Text = producto == null ? "Stock disponible: -" : $"Stock disponible: {producto.Stock}";
        if (producto != null && !PrecioEditable)
        {
            nudPrecio.Value = Math.Min(producto.Precio, nudPrecio.Maximum);
        }
    }

    private void ActualizarTotal()
    {
        lblTotal.Text = $"Total: {_lineas.Sum(l => l.Subtotal):C2}";
    }

    // ---------- Acciones ----------
    private void AgregarLinea()
    {
        var producto = ProductoActual();
        if (producto == null) throw new InvalidOperationException("Seleccione un producto.");

        int cantidad = (int)nudCantidad.Value;
        var existente = _lineas.FirstOrDefault(l => l.IdProducto == producto.IdProducto);
        int yaAgregado = existente?.Cantidad ?? 0;

        if (ControlaStock && yaAgregado + cantidad > producto.Stock)
            throw new InvalidOperationException(
                $"Stock insuficiente. Disponible: {producto.Stock}. Ya agregado a la {Documento.ToLower()}: {yaAgregado}.");

        if (PrecioEditable && nudPrecio.Value <= 0)
            throw new InvalidOperationException("Ingrese el precio de compra.");

        decimal precio = PrecioEditable ? nudPrecio.Value : producto.Precio;

        if (existente != null)
        {
            existente.Cantidad += cantidad;
            existente.Precio = precio;
        }
        else
        {
            _lineas.Add(new LineaVista
            {
                IdProducto = producto.IdProducto,
                Producto = producto.Nombre,
                Cantidad = cantidad,
                Precio = precio
            });
        }

        _lineas.ResetBindings();
        nudCantidad.Value = 1;
        ActualizarTotal();
    }

    private void QuitarLinea()
    {
        if (dgvLineas.CurrentRow?.DataBoundItem is not LineaVista linea)
            throw new InvalidOperationException("Seleccione la línea que desea quitar.");
        _lineas.Remove(linea);
        _lineas.ResetBindings();
        ActualizarTotal();
    }

    private void GuardarDocumento()
    {
        if (cboTercero.SelectedValue is not int idTercero)
            throw new InvalidOperationException($"Seleccione un {Tercero.ToLower()}.");

        var lineas = _lineas
            .Select(l => new LineaDetalle { IdProducto = l.IdProducto, Cantidad = l.Cantidad, Precio = l.Precio })
            .ToList();

        decimal total = _lineas.Sum(l => l.Subtotal);
        int id = Registrar(idTercero, lineas);

        _lineas.Clear();
        ActualizarTotal();
        CargarCatalogo();
        MessageBox.Show($"{Documento} registrada correctamente.\nNúmero: {id}\nTotal: {total:C2}",
            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CargarHistorial()
    {
        dgvHistorial.DataSource = ListarHistorial();
        Formato(dgvHistorial, "Fecha", "dd/MM/yyyy HH:mm");
        Formato(dgvHistorial, "Total", "C2");
        MostrarDetalle();
    }

    private void MostrarDetalle()
    {
        if (dgvHistorial.CurrentRow == null || dgvHistorial.CurrentRow.Cells.Count == 0)
        {
            dgvDetalle.DataSource = null;
            return;
        }
        int id = Convert.ToInt32(dgvHistorial.CurrentRow.Cells[0].Value);
        dgvDetalle.DataSource = ListarDetalle(id);
        Formato(dgvDetalle, "PrecioUnitario", "C2");
        Formato(dgvDetalle, "Subtotal", "C2");
    }

    private void AnularSeleccionado()
    {
        if (dgvHistorial.CurrentRow == null)
            throw new InvalidOperationException($"Seleccione una {Documento.ToLower()} del historial.");

        int id = Convert.ToInt32(dgvHistorial.CurrentRow.Cells[0].Value);
        var respuesta = MessageBox.Show(
            $"¿Desea anular la {Documento.ToLower()} N° {id}? El inventario se ajustará automáticamente.",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        Anular(id);
        CargarHistorial();
        CargarCatalogo();
    }

    private void Ejecutar(Action accion)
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
}
