using TiendaElectronica.Business.Services;
namespace TiendaElectronica.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            new BaseDatosService().Inicializar();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "No se pudo conectar con SQL Server en Docker.\n\n" +
                "Verifique que Docker Desktop esté encendido y que el contenedor 'sqltienda' esté corriendo. " +
                "Espere unos segundos si acaba de iniciarlo.\n\nDetalle: " + (ex.InnerException?.Message ?? ex.Message),
                "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new FrmLogin());
    }
}
