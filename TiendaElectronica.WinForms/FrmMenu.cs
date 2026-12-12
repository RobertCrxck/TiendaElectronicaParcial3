using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmMenu : Form
{
    public FrmMenu(Usuario usuario)
    {
        Text = "Tienda Electrónica - Menú principal";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(560, 330);

        var menu = new MenuStrip();
        var mnuCatalogos = new ToolStripMenuItem("Catálogos");
        mnuCatalogos.DropDownItems.Add("Categorías", null, (s, e) => Abrir(new FrmCategorias()));
        mnuCatalogos.DropDownItems.Add("Marcas", null, (s, e) => Abrir(new FrmMarcas()));
        mnuCatalogos.DropDownItems.Add("Productos", null, (s, e) => Abrir(new FrmProductos()));
        mnuCatalogos.DropDownItems.Add("Proveedores", null, (s, e) => Abrir(new FrmProveedores()));
        mnuCatalogos.DropDownItems.Add("Clientes", null, (s, e) => Abrir(new FrmClientes()));
        mnuCatalogos.DropDownItems.Add("Usuarios", null, (s, e) => Abrir(new FrmUsuarios()));
        var mnuOperaciones = new ToolStripMenuItem("Operaciones");
        mnuOperaciones.DropDownItems.Add("Ventas", null, (s, e) => Abrir(new FrmVentas(usuario)));
        mnuOperaciones.DropDownItems.Add("Compras", null, (s, e) => Abrir(new FrmCompras(usuario)));
        mnuOperaciones.DropDownItems.Add("Inventario", null, (s, e) => Abrir(new FrmInventario()));
        var mnuSalir = new ToolStripMenuItem("Cerrar sesión", null, (s, e) => Close());
        menu.Items.Add(mnuCatalogos);
        menu.Items.Add(mnuOperaciones);
        menu.Items.Add(mnuSalir);
        MainMenuStrip = menu;

        var lblBienvenida = new Label
        {
            Text = $"Bienvenido, {usuario.NombreCompleto}\nRol: {usuario.Rol}",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
        };

        Controls.Add(lblBienvenida);
        Controls.Add(menu);
    }

    private static void Abrir(Form formulario)
    {
        using (formulario) formulario.ShowDialog();
    }
}
