using System.Collections;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Business.Services;
using TiendaElectronica.Domain.Entities;
namespace TiendaElectronica.WinForms;

public class FrmCompras : FrmDocumentoBase
{
    private readonly CompraService _compras = new();
    private readonly ProveedorService _proveedores = new();

    public FrmCompras(Usuario usuario) : base(usuario) { }

    protected override string Documento => "Compra";
    protected override string Tercero => "Proveedor";
    protected override bool PrecioEditable => true;
    protected override bool ControlaStock => false;

    protected override List<ItemCombo> CargarTerceros() =>
        _proveedores.Listar().Select(p => new ItemCombo(p.IdProveedor, p.Nombre)).ToList();

    protected override int Registrar(int idTercero, List<LineaDetalle> lineas) =>
        _compras.Registrar(idTercero, UsuarioActual.IdUsuario, lineas);

    protected override IList ListarHistorial() => _compras.Listar();
    protected override IList ListarDetalle(int idDocumento) => _compras.ListarDetalle(idDocumento);
    protected override void Anular(int idDocumento) => _compras.Anular(idDocumento);
}
