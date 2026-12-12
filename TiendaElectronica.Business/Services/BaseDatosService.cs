using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class BaseDatosService
{
    public void Inicializar() => DbInicializador.Inicializar();
}
