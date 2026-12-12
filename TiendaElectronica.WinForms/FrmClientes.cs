using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmClientes : FrmCrudBase
{
    private readonly TextBox txtNombre = new();
    private readonly TextBox txtApellido = new();
    private readonly TextBox txtDui = new();
    private readonly TextBox txtTelefono = new();
    private readonly TextBox txtCorreo = new();
    private readonly ClienteService _servicio = new();

    public FrmClientes()
    {
        Text = "Catálogo de Clientes";
        ClientSize = new Size(900, 620);
        grpDatos.Height = 210;
        AgregarCampo("Nombre:", txtNombre);
        AgregarCampo("Apellido:", txtApellido);
        AgregarCampo("DUI:", txtDui);
        AgregarCampo("Teléfono:", txtTelefono);
        AgregarCampo("Correo:", txtCorreo);
        Load += (s, e) => CargarDatos();
    }

    private void CargarDatos()
    {
        Ejecutar(() =>
        {
            dgvDatos.DataSource = _servicio.Listar();
            dgvDatos.Columns["IdCliente"]!.Visible = false;
            dgvDatos.ClearSelection();
        });
    }

    private static string? Nulo(string t) => string.IsNullOrWhiteSpace(t) ? null : t.Trim();

    private Cliente LeerCampos() => new()
    {
        IdCliente = idSeleccionado ?? 0,
        Nombre = txtNombre.Text.Trim(),
        Apellido = txtApellido.Text.Trim(),
        Dui = Nulo(txtDui.Text),
        Telefono = Nulo(txtTelefono.Text),
        Correo = Nulo(txtCorreo.Text)
    };

    protected override void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado != null) { Info("Hay un registro seleccionado. Use Editar o Limpiar."); return; }
        Ejecutar(() =>
        {
            _servicio.Insertar(LeerCampos());
            Info("Cliente guardado correctamente.");
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void BtnEditar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado == null) { Info("Seleccione primero un registro de la tabla."); return; }
        Ejecutar(() =>
        {
            _servicio.Actualizar(LeerCampos());
            Info("Cliente actualizado correctamente.");
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void BtnEliminar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado == null) { Info("Seleccione primero un registro de la tabla."); return; }
        if (!Confirmar("¿Desea eliminar el cliente seleccionado?")) return;
        Ejecutar(() =>
        {
            _servicio.Eliminar(idSeleccionado.Value);
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDatos.Rows[e.RowIndex].DataBoundItem is not ClienteVista c) return;
        idSeleccionado = c.IdCliente;
        txtNombre.Text = c.Nombre;
        txtApellido.Text = c.Apellido;
        txtDui.Text = c.Dui ?? string.Empty;
        txtTelefono.Text = c.Telefono ?? string.Empty;
        txtCorreo.Text = c.Correo ?? string.Empty;
    }
}
