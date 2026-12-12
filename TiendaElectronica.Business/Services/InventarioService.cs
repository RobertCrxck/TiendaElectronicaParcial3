using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class InventarioService
{
    // Por debajo (o igual) a este valor el producto se marca como "Stock bajo"
    public const int StockBajo = 5;

    public List<InventarioVista> Listar(string? filtro, bool soloBajo)
    {
        using var db = DbContextFactory.Crear();
        var consulta = db.Productos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var f = filtro.Trim();
            consulta = consulta.Where(p => p.Nombre.Contains(f) || p.Codigo.Contains(f));
        }
        if (soloBajo)
        {
            consulta = consulta.Where(p => p.Stock <= StockBajo);
        }

        var datos = consulta.OrderBy(p => p.Nombre)
            .Select(p => new
            {
                p.IdProducto,
                p.Codigo,
                p.Nombre,
                Categoria = p.Categoria!.Nombre,
                Marca = p.Marca!.Nombre,
                p.Stock,
                p.Precio
            }).ToList();

        return datos.Select(p => new InventarioVista
        {
            IdProducto = p.IdProducto,
            Codigo = p.Codigo,
            Producto = p.Nombre,
            Categoria = p.Categoria,
            Marca = p.Marca,
            Stock = p.Stock,
            Precio = p.Precio,
            Valor = p.Stock * p.Precio,
            Estado = p.Stock == 0 ? "Agotado" : p.Stock <= StockBajo ? "Stock bajo" : "Disponible"
        }).ToList();
    }

    // Kardex: entradas (compras) y salidas (ventas) de un producto
    public List<MovimientoVista> Kardex(int idProducto)
    {
        using var db = DbContextFactory.Crear();

        var entradas = db.DetallesCompra.AsNoTracking()
            .Where(d => d.IdProducto == idProducto)
            .Select(d => new { d.Compra!.Fecha, d.IdCompra, d.Cantidad, d.PrecioCompra })
            .ToList();

        var salidas = db.DetallesVenta.AsNoTracking()
            .Where(d => d.IdProducto == idProducto)
            .Select(d => new { d.Venta!.Fecha, d.IdVenta, d.Cantidad, d.PrecioUnitario })
            .ToList();

        var movimientos = new List<MovimientoVista>();
        movimientos.AddRange(entradas.Select(e => new MovimientoVista
        {
            Fecha = e.Fecha,
            Tipo = "Entrada (compra)",
            Documento = "Compra #" + e.IdCompra,
            Cantidad = e.Cantidad,
            PrecioUnitario = e.PrecioCompra
        }));
        movimientos.AddRange(salidas.Select(s => new MovimientoVista
        {
            Fecha = s.Fecha,
            Tipo = "Salida (venta)",
            Documento = "Venta #" + s.IdVenta,
            Cantidad = s.Cantidad,
            PrecioUnitario = s.PrecioUnitario
        }));

        return movimientos.OrderByDescending(m => m.Fecha).ToList();
    }
}
