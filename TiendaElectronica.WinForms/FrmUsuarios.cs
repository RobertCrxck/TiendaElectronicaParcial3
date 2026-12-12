using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmUsuarios : FrmCrudBase
{
    private readonly TextBox txtUsuario = new();
    private readonly TextBox txtNombreCompleto = new();
    private readonly TextBox txtContrasena = new() { UseSystemPasswordChar = true };
    private readonly ComboBox cboRol = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly UsuarioService _servicio = new();

    public FrmUsuarios()
    {
        Text = "Catálogo de Usuarios";
        grpDatos.Height = 180;
        cboRol.Items.AddRange(new object[] { "Administrador", "Vendedor" });
        AgregarCampo("Usuario:", txtUsuario);
        AgregarCampo("Nombre completo:", txtNombreCompleto);
        AgregarCampo("Contraseña:", txtContrasena);
        AgregarCampo("Rol:", cboRol);
        Load += (s, e) => CargarDatos();
    }

    private void CargarDatos()
    {
        Ejecutar(() =>
        {
            dgvDatos.DataSource = _servicio.Listar();
            dgvDatos.Columns["IdUsuario"]!.Visible = false;
            dgvDatos.ClearSelection();
        });
    }

    private Usuario LeerCampos() => new()
    {
        IdUsuario = idSeleccionado ?? 0,
        NombreUsuario = txtUsuario.Text.Trim(),
        NombreCompleto = txtNombreCompleto.Text.Trim(),
        Rol = cboRol.SelectedItem?.ToString() ?? string.Empty
    };

    protected override void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado != null) { Info("Hay un registro seleccionado. Use Editar o Limpiar."); return; }
        Ejecutar(() =>
        {
            _servicio.Insertar(LeerCampos(), txtContrasena.Text);
            Info("Usuario guardado correctamente.");
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void BtnEditar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado == null) { Info("Seleccione primero un registro de la tabla."); return; }
        Ejecutar(() =>
        {
            // Contraseña vacía = se conserva la actual
            _servicio.Actualizar(LeerCampos(), txtContrasena.Text);
            Info("Usuario actualizado correctamente.");
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void BtnEliminar_Click(object? sender, EventArgs e)
    {
        if (idSeleccionado == null) { Info("Seleccione primero un registro de la tabla."); return; }
        if (!Confirmar("¿Desea eliminar el usuario seleccionado?")) return;
        Ejecutar(() =>
        {
            _servicio.Eliminar(idSeleccionado.Value);
            LimpiarCampos(); CargarDatos();
        });
    }

    protected override void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDatos.Rows[e.RowIndex].DataBoundItem is not UsuarioVista u) return;
        idSeleccionado = u.IdUsuario;
        txtUsuario.Text = u.NombreUsuario;
        txtNombreCompleto.Text = u.NombreCompleto;
        txtContrasena.Clear(); // vacío = no cambiar contraseña
        cboRol.SelectedItem = u.Rol;
    }
}
