using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmMarcas : FrmCrudBase
{
    private readonly TextBox txtNombre = new();
    private readonly TextBox txtPais = new();
    private readonly MarcaService _servicio = new();

    public FrmMarcas()
    {
        Text = "Catálogo de Marcas";
        grpDatos.Height = 120;
        AgregarCampo("Nombre:", txtNombre);
        AgregarCampo("País de origen:", txtPais);
        Load += (s, e) => CargarDatos();
    }

    // VER
    private void CargarDatos()
    {
        Ejecutar(() =>
        {
            dgvDatos.DataSource = _servicio.Listar();
            dgvDatos.Columns["IdMarca"]!.Visible = false;
            dgvDatos.ClearSelection();
        });
    }

    private Marca LeerCampos() => new()
    {
        IdMarca = idSeleccionado ?? 0,
        Nombre = txtNombre.Text.Trim(),
        PaisOrigen = string.IsNullOrWhiteSpace(txtPais.Text) ? null : txtPais.Text.Trim()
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
            Info("Marca guardada correctamente.");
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
            Info("Marca actualizada correctamente.");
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
        if (!Confirmar("¿Desea eliminar la marca seleccionada?")) return;
        Ejecutar(() =>
        {
            _servicio.Eliminar(idSeleccionado.Value);
            LimpiarCampos();
            CargarDatos();
        });
    }

    protected override void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDatos.Rows[e.RowIndex].DataBoundItem is not MarcaVista m) return;
        idSeleccionado = m.IdMarca;
        txtNombre.Text = m.Nombre;
        txtPais.Text = m.PaisOrigen ?? string.Empty;
    }
}
