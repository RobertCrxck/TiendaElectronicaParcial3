using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class ProductoService
{
    // VER
    public List<ProductoVista> Listar()
    {
        using var db = DbContextFactory.Crear();
        return db.Productos.AsNoTracking()
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoVista
            {
                IdProducto = p.IdProducto,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                IdCategoria = p.IdCategoria,
                IdMarca = p.IdMarca,
                Categoria = p.Categoria!.Nombre,
                Marca = p.Marca!.Nombre
            }).ToList();
    }

    // INSERTAR
    public void Insertar(Producto producto)
    {
        ValidarProducto(producto);
        using var db = DbContextFactory.Crear();
        try
        {
            db.Productos.Add(producto);
            db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("No se pudo guardar. Verifique que el código no esté repetido.");
        }
    }

    // EDITAR
    public void Actualizar(Producto producto)
    {
        ValidarProducto(producto);
        using var db = DbContextFactory.Crear();
        try
        {
            db.Productos.Update(producto);
            db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("No se pudo actualizar. Verifique que el código no esté repetido.");
        }
    }

    public void Eliminar(int id)
    {
        using var db = DbContextFactory.Crear();
        var producto = db.Productos.Find(id);
        if (producto == null) return;
        try
        {
            db.Productos.Remove(producto);
            db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("No se puede eliminar: el producto tiene ventas asociadas.");
        }
    }

    private static void ValidarProducto(Producto p)
    {
        Validador.Validar(p);
        if (p.Precio < 0) throw new InvalidOperationException("El precio no puede ser negativo.");
        if (p.Stock < 0) throw new InvalidOperationException("El stock no puede ser negativo.");
        if (p.IdCategoria <= 0) throw new InvalidOperationException("Seleccione una categoría.");
        if (p.IdMarca <= 0) throw new InvalidOperationException("Seleccione una marca.");
    }
}
