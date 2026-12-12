using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmProveedores : FrmCrudBase
{
    private readonly TextBox txtNombre = new();
    private readonly TextBox txtTelefono = new();
    private readonly TextBox txtCorreo = new();
    private readonly ProveedorService _servicio = new();

    public FrmProveedores()
    {
        Text = "Catálogo de Proveedores";
        grpDatos.Height = 150;
        AgregarCampo("Nombre:", txtNombre);
        AgregarCampo("Teléfono:", txtTelefono);
        AgregarCampo("Correo:", txtCorreo);
        Load += (s, e) => CargarDatos();
    }

    private void CargarDatos()
    {
        Ejecutar(() =>
        {
            dgvDatos.DataSource = _servicio.Listar();
            dgvDatos.Columns["IdProveedor"]!.Visible = false;
            dgvDatos.ClearSelection();
        });
    }

    private static string? Nulo(string t) => string.IsNullOrWhiteSpace(t) ? null : t.Trim();

    private Proveedor LeerCampos() => new()
    {
        IdProveedor = idSeleccionado ?? 0,
        Nombre = txtNombre.Text.Trim(),
        Telefono = Nulo(txtTelefono.Text),
        Correo = Nulo(txtCorreo.Text)
    };

    protected override void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado != null) { Info("Hay un registro seleccionado. Use Editar o Limpiar."); return; }
        Ejecutar(() =>
        {
            _servicio.Insertar(LeerCampos());
            Info("Proveedor guardado correctamente.");
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void BtnEditar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado == null) { Info("Seleccione primero un registro de la tabla."); return; }
        Ejecutar(() =>
        {
            _servicio.Actualizar(LeerCampos());
            Info("Proveedor actualizado correctamente.");
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void BtnEliminar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado == null) { Info("Seleccione primero un registro de la tabla."); return; }
        if (!Confirmar("¿Desea eliminar el proveedor seleccionado?")) return;
        Ejecutar(() =>
        {
            _servicio.Eliminar(idSeleccionado.Value);
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDatos.Rows[e.RowIndex].DataBoundItem is not ProveedorVista p) return;
        idSeleccionado = p.IdProveedor;
        txtNombre.Text = p.Nombre;
        txtTelefono.Text = p.Telefono ?? string.Empty;
        txtCorreo.Text = p.Correo ?? string.Empty;
    }
}
