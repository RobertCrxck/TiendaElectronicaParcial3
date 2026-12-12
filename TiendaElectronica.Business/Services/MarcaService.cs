using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class MarcaService
{
    // VER
    public List<MarcaVista> Listar()
    {
        using var db = DbContextFactory.Crear();
        return db.Marcas.AsNoTracking()
            .OrderBy(m => m.Nombre)
            .Select(m => new MarcaVista
            {
                IdMarca = m.IdMarca,
                Nombre = m.Nombre,
                PaisOrigen = m.PaisOrigen
            }).ToList();
    }

    // INSERTAR
    public void Insertar(Marca marca)
    {
        Validador.Validar(marca);
        using var db = DbContextFactory.Crear();
        db.Marcas.Add(marca);
        db.SaveChanges();
    }

    // EDITAR
    public void Actualizar(Marca marca)
    {
        Validador.Validar(marca);
        using var db = DbContextFactory.Crear();
        db.Marcas.Update(marca);
        db.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var db = DbContextFactory.Crear();
        var marca = db.Marcas.Find(id);
        if (marca == null) return;
        try
        {
            db.Marcas.Remove(marca);
            db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("No se puede eliminar: la marca tiene productos asociados.");
        }
    }
}
