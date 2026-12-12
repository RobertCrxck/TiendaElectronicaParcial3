using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class CategoriaService
{
    // VER
    public List<CategoriaVista> Listar()
    {
        using var db = DbContextFactory.Crear();
        return db.Categorias.AsNoTracking()
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaVista
            {
                IdCategoria = c.IdCategoria,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion
            }).ToList();
    }

    // INSERTAR
    public void Insertar(Categoria categoria)
    {
        Validador.Validar(categoria);
        using var db = DbContextFactory.Crear();
        db.Categorias.Add(categoria);
        db.SaveChanges();
    }

    // EDITAR
    public void Actualizar(Categoria categoria)
    {
        Validador.Validar(categoria);
        using var db = DbContextFactory.Crear();
        db.Categorias.Update(categoria);
        db.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var db = DbContextFactory.Crear();
        var categoria = db.Categorias.Find(id);
        if (categoria == null) return;
        try
        {
            db.Categorias.Remove(categoria);
            db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("No se puede eliminar: la categoría tiene productos asociados.");
        }
    }
}
