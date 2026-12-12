using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmProductos : FrmCrudBase
{
    private readonly TextBox txtCodigo = new();
    private readonly TextBox txtNombre = new();
    private readonly TextBox txtDescripcion = new();
    private readonly NumericUpDown nudPrecio = new() { DecimalPlaces = 2, Maximum = 99999999, ThousandsSeparator = true };
    private readonly NumericUpDown nudStock = new() { Maximum = 1000000 };
    private readonly ComboBox cboCategoria = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cboMarca = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    private readonly ProductoService _servicio = new();
    private readonly CategoriaService _categorias = new();
    private readonly MarcaService _marcas = new();

    public FrmProductos()
    {
        Text = "Catálogo de Productos";
        ClientSize = new Size(900, 680);
        grpDatos.Height = 285;

        AgregarCampo("Código:", txtCodigo);
        AgregarCampo("Nombre:", txtNombre);
        AgregarCampo("Descripción:", txtDescripcion);
        AgregarCampo("Precio:", nudPrecio);
        AgregarCampo("Stock:", nudStock);
        AgregarCampo("Categoría:", cboCategoria);
        AgregarCampo("Marca:", cboMarca);

        Load += (s, e) =>
        {
            CargarCombos();
            CargarDatos();
        };
    }

    private void CargarCombos()
    {
        Ejecutar(() =>
        {
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "IdCategoria";
            cboCategoria.DataSource = _categorias.Listar();
            cboCategoria.SelectedIndex = -1;

            cboMarca.DisplayMember = "Nombre";
            cboMarca.ValueMember = "IdMarca";
            cboMarca.DataSource = _marcas.Listar();
            cboMarca.SelectedIndex = -1;
        });
    }

    // VER
    private void CargarDatos()
    {
        Ejecutar(() =>
        {
            dgvDatos.DataSource = _servicio.Listar();
            dgvDatos.Columns["IdProducto"]!.Visible = false;
            dgvDatos.Columns["IdCategoria"]!.Visible = false;
            dgvDatos.Columns["IdMarca"]!.Visible = false;
            dgvDatos.Columns["Precio"]!.DefaultCellStyle.Format = "C2";
            dgvDatos.ClearSelection();
        });
    }

    private Producto LeerCampos() => new()
    {
        IdProducto = idSeleccionado ?? 0,
        Codigo = txtCodigo.Text.Trim(),
        Nombre = txtNombre.Text.Trim(),
        Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
        Precio = nudPrecio.Value,
        Stock = (int)nudStock.Value,
        IdCategoria = cboCategoria.SelectedValue is int c ? c : 0,
        IdMarca = cboMarca.SelectedValue is int m ? m : 0
    };

    // INSERTAR
    protected override void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado != null)
        {
            Info("Hay un registro seleccionado. Use Editar para modificarlo o Limpiar para crear uno nuevo.");
            return;
        }
        Ejecutar(() =>
        {
            _servicio.Insertar(LeerCampos());
            Info("Producto guardado correctamente.");
            LimpiarCampos();
            CargarDatos();
        });
    }

    // EDITAR
    protected override void BtnEditar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado == null)
        {
            Info("Seleccione primero un registro de la tabla.");
            return;
        }
        Ejecutar(() =>
        {
            _servicio.Actualizar(LeerCampos());
            Info("Producto actualizado correctamente.");
            LimpiarCampos();
            CargarDatos();
        });
    }

    protected override void BtnEliminar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado == null)
        {
            Info("Seleccione primero un registro de la tabla.");
            return;
        }
        if (!Confirmar("¿Desea eliminar el producto seleccionado?")) return;
        Ejecutar(() =>
        {
            _servicio.Eliminar(idSeleccionado.Value);
            LimpiarCampos();
            CargarDatos();
        });
    }

    protected override void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDatos.Rows[e.RowIndex].DataBoundItem is not ProductoVista p) return;
        idSeleccionado = p.IdProducto;
        txtCodigo.Text = p.Codigo;
        txtNombre.Text = p.Nombre;
        txtDescripcion.Text = p.Descripcion ?? string.Empty;
        nudPrecio.Value = p.Precio;
        nudStock.Value = p.Stock;
        cboCategoria.SelectedValue = p.IdCategoria;
        cboMarca.SelectedValue = p.IdMarca;
    }
}
