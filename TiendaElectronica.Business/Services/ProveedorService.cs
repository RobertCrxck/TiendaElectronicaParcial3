using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class ProveedorService
{
    public List<ProveedorVista> Listar()
    {
        using var db = DbContextFactory.Crear();
        return db.Proveedores.AsNoTracking().OrderBy(p => p.Nombre)
            .Select(p => new ProveedorVista
            {
                IdProveedor = p.IdProveedor, Nombre = p.Nombre, Telefono = p.Telefono, Correo = p.Correo
            }).ToList();
    }

    public void Insertar(Proveedor proveedor)
    {
        Validador.Validar(proveedor);
        using var db = DbContextFactory.Crear();
        db.Proveedores.Add(proveedor);
        db.SaveChanges();
    }

    public void Actualizar(Proveedor proveedor)
    {
        Validador.Validar(proveedor);
        using var db = DbContextFactory.Crear();
        db.Proveedores.Update(proveedor);
        db.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var db = DbContextFactory.Crear();
        var p = db.Proveedores.Find(id);
        if (p == null) return;
        try { db.Proveedores.Remove(p); db.SaveChanges(); }
        catch (DbUpdateException)
        { throw new InvalidOperationException("No se puede eliminar: el proveedor tiene productos asociados."); }
    }
}
