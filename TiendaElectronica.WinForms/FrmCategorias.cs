using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmCategorias : FrmCrudBase
{
    private readonly TextBox txtNombre = new();
    private readonly TextBox txtDescripcion = new();
    private readonly CategoriaService _servicio = new();

    public FrmCategorias()
    {
        Text = "Catálogo de Categorías";
        grpDatos.Height = 120;
        AgregarCampo("Nombre:", txtNombre);
        AgregarCampo("Descripción:", txtDescripcion);
        Load += (s, e) => CargarDatos();
    }

    // VER
    private void CargarDatos()
    {
        Ejecutar(() =>
        {
            dgvDatos.DataSource = _servicio.Listar();
            dgvDatos.Columns["IdCategoria"]!.Visible = false;
            dgvDatos.ClearSelection();
        });
    }

    private Categoria LeerCampos() => new()
    {
        IdCategoria = idSeleccionado ?? 0,
        Nombre = txtNombre.Text.Trim(),
        Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim()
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
            Info("Categoría guardada correctamente.");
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
            Info("Categoría actualizada correctamente.");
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
        if (!Confirmar("¿Desea eliminar la categoría seleccionada?")) return;
        Ejecutar(() =>
        {
            _servicio.Eliminar(idSeleccionado.Value);
            LimpiarCampos();
            CargarDatos();
        });
    }

    protected override void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDatos.Rows[e.RowIndex].DataBoundItem is not CategoriaVista c) return;
        idSeleccionado = c.IdCategoria;
        txtNombre.Text = c.Nombre;
        txtDescripcion.Text = c.Descripcion ?? string.Empty;
    }
}
