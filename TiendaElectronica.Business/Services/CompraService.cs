using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class CompraService
{
    // Registra la compra y sus detalles, y aumenta el stock (todo en una transacción)
    public int Registrar(int idProveedor, int idUsuario, List<LineaDetalle> lineas)
    {
        if (idProveedor <= 0) throw new InvalidOperationException("Seleccione un proveedor.");
        if (lineas == null || lineas.Count == 0)
            throw new InvalidOperationException("Agregue al menos un producto a la compra.");

        using var db = DbContextFactory.Crear();
        using var tx = db.Database.BeginTransaction();

        var compra = new Compra { Fecha = DateTime.Now, IdProveedor = idProveedor, IdUsuario = idUsuario };

        foreach (var linea in lineas)
        {
            if (linea.Cantidad <= 0)
                throw new InvalidOperationException("La cantidad debe ser mayor que cero.");
            if (linea.Precio <= 0)
                throw new InvalidOperationException("El precio de compra debe ser mayor que cero.");

            var producto = db.Productos.Find(linea.IdProducto)
                ?? throw new InvalidOperationException("Un producto de la compra ya no existe.");

            producto.Stock += linea.Cantidad;
            compra.Detalles.Add(new DetalleCompra
            {
                IdProducto = producto.IdProducto,
                Cantidad = linea.Cantidad,
                PrecioCompra = linea.Precio
            });
            compra.Total += linea.Cantidad * linea.Precio;
        }

        db.Compras.Add(compra);
        db.SaveChanges();
        tx.Commit();
        return compra.IdCompra;
    }

    public List<CompraVista> Listar()
    {
        using var db = DbContextFactory.Crear();
        return db.Compras.AsNoTracking()
            .OrderByDescending(c => c.IdCompra)
            .Select(c => new CompraVista
            {
                IdCompra = c.IdCompra,
                Fecha = c.Fecha,
                Proveedor = c.Proveedor!.Nombre,
                Comprador = c.Usuario!.NombreCompleto,
                Total = c.Total
            }).ToList();
    }

    public List<DetalleVista> ListarDetalle(int idCompra)
    {
        using var db = DbContextFactory.Crear();
        return db.DetallesCompra.AsNoTracking()
            .Where(d => d.IdCompra == idCompra)
            .Select(d => new DetalleVista
            {
                Producto = d.Producto!.Nombre,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioCompra,
                Subtotal = d.Cantidad * d.PrecioCompra
            }).ToList();
    }

    // Anula la compra y descuenta las unidades; no se puede si ya se vendieron
    public void Anular(int idCompra)
    {
        using var db = DbContextFactory.Crear();
        using var tx = db.Database.BeginTransaction();

        var compra = db.Compras.Include(c => c.Detalles).FirstOrDefault(c => c.IdCompra == idCompra)
            ?? throw new InvalidOperationException("La compra no existe.");

        foreach (var detalle in compra.Detalles)
        {
            var producto = db.Productos.Find(detalle.IdProducto);
            if (producto == null) continue;
            if (producto.Stock < detalle.Cantidad)
                throw new InvalidOperationException(
                    $"No se puede anular: de \"{producto.Nombre}\" ya se vendieron unidades de esta compra.");
            producto.Stock -= detalle.Cantidad;
        }

        db.DetallesCompra.RemoveRange(compra.Detalles);
        db.Compras.Remove(compra);
        db.SaveChanges();
        tx.Commit();
    }
}
