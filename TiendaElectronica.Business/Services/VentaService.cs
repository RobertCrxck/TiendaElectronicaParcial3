using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class VentaService
{
    // Registra la venta y sus detalles, y descuenta el stock (todo en una transacción)
    public int Registrar(int idCliente, int idUsuario, List<LineaDetalle> lineas)
    {
        if (idCliente <= 0) throw new InvalidOperationException("Seleccione un cliente.");
        if (lineas == null || lineas.Count == 0)
            throw new InvalidOperationException("Agregue al menos un producto a la venta.");

        var agrupadas = lineas
            .GroupBy(l => l.IdProducto)
            .Select(g => new { IdProducto = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
            .ToList();

        using var db = DbContextFactory.Crear();
        using var tx = db.Database.BeginTransaction();

        var venta = new Venta { Fecha = DateTime.Now, IdCliente = idCliente, IdUsuario = idUsuario };

        foreach (var linea in agrupadas)
        {
            if (linea.Cantidad <= 0)
                throw new InvalidOperationException("La cantidad debe ser mayor que cero.");

            var producto = db.Productos.Find(linea.IdProducto)
                ?? throw new InvalidOperationException("Un producto de la venta ya no existe.");

            if (producto.Stock < linea.Cantidad)
                throw new InvalidOperationException(
                    $"Stock insuficiente de \"{producto.Nombre}\". Disponible: {producto.Stock}.");

            producto.Stock -= linea.Cantidad;
            venta.Detalles.Add(new DetalleVenta
            {
                IdProducto = producto.IdProducto,
                Cantidad = linea.Cantidad,
                PrecioUnitario = producto.Precio
            });
            venta.Total += linea.Cantidad * producto.Precio;
        }

        db.Ventas.Add(venta);
        db.SaveChanges();
        tx.Commit();
        return venta.IdVenta;
    }

    public List<VentaVista> Listar()
    {
        using var db = DbContextFactory.Crear();
        return db.Ventas.AsNoTracking()
            .OrderByDescending(v => v.IdVenta)
            .Select(v => new VentaVista
            {
                IdVenta = v.IdVenta,
                Fecha = v.Fecha,
                Cliente = v.Cliente!.Nombre + " " + v.Cliente.Apellido,
                Vendedor = v.Usuario!.NombreCompleto,
                Total = v.Total
            }).ToList();
    }

    public List<DetalleVista> ListarDetalle(int idVenta)
    {
        using var db = DbContextFactory.Crear();
        return db.DetallesVenta.AsNoTracking()
            .Where(d => d.IdVenta == idVenta)
            .Select(d => new DetalleVista
            {
                Producto = d.Producto!.Nombre,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Cantidad * d.PrecioUnitario
            }).ToList();
    }

    // Anula la venta y devuelve las unidades al inventario
    public void Anular(int idVenta)
    {
        using var db = DbContextFactory.Crear();
        using var tx = db.Database.BeginTransaction();

        var venta = db.Ventas.Include(v => v.Detalles).FirstOrDefault(v => v.IdVenta == idVenta)
            ?? throw new InvalidOperationException("La venta no existe.");

        foreach (var detalle in venta.Detalles)
        {
            var producto = db.Productos.Find(detalle.IdProducto);
            if (producto != null) producto.Stock += detalle.Cantidad;
        }

        db.DetallesVenta.RemoveRange(venta.Detalles);
        db.Ventas.Remove(venta);
        db.SaveChanges();
        tx.Commit();
    }
}
