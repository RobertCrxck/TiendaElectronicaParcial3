using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Data;
namespace TiendaElectronica.Business.Services;

public class ClienteService
{
    public List<ClienteVista> Listar()
    {
        using var db = DbContextFactory.Crear();
        return db.Clientes.AsNoTracking().OrderBy(c => c.Apellido).ThenBy(c => c.Nombre)
            .Select(c => new ClienteVista
            {
                IdCliente = c.IdCliente, Nombre = c.Nombre, Apellido = c.Apellido,
                Dui = c.Dui, Telefono = c.Telefono, Correo = c.Correo
            }).ToList();
    }

    public void Insertar(Cliente cliente)
    {
        Validador.Validar(cliente);
        using var db = DbContextFactory.Crear();
        db.Clientes.Add(cliente);
        db.SaveChanges();
    }

    public void Actualizar(Cliente cliente)
    {
        Validador.Validar(cliente);
        using var db = DbContextFactory.Crear();
        db.Clientes.Update(cliente);
        db.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var db = DbContextFactory.Crear();
        var c = db.Clientes.Find(id);
        if (c == null) return;
        try { db.Clientes.Remove(c); db.SaveChanges(); }
        catch (DbUpdateException)
        { throw new InvalidOperationException("No se puede eliminar: el cliente tiene ventas asociadas."); }
    }
}
