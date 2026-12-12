using System.Collections;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmVentas : FrmDocumentoBase
{
    private readonly VentaService _ventas = new();
    private readonly ClienteService _clientes = new();

    public FrmVentas(Usuario usuario) : base(usuario) { }

    protected override string Documento => "Venta";
    protected override string Tercero => "Cliente";
    protected override bool PrecioEditable => false;
    protected override bool ControlaStock => true;

    protected override List<ItemCombo> CargarTerceros() =>
        _clientes.Listar().Select(c => new ItemCombo(c.IdCliente, $"{c.Nombre} {c.Apellido}")).ToList();

    protected override int Registrar(int idTercero, List<LineaDetalle> lineas) =>
        _ventas.Registrar(idTercero, UsuarioActual.IdUsuario, lineas);

    protected override IList ListarHistorial() => _ventas.Listar();
    protected override IList ListarDetalle(int idDocumento) => _ventas.ListarDetalle(idDocumento);
    protected override void Anular(int idDocumento) => _ventas.Anular(idDocumento);
}
