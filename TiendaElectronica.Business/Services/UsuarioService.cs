using Microsoft.EntityFrameworkCore;
using TiendaElectronica.Business.Models;
using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Data;
using TiendaElectronica.Infrastructure.Security;
namespace TiendaElectronica.Business.Services;

public class UsuarioService
{
    public Usuario? Login(string nombreUsuario, string contrasena)
    {
        using var db = DbContextFactory.Crear();
        var hash = Seguridad.Hash(contrasena);
        return db.Usuarios.AsNoTracking()
            .FirstOrDefault(u => u.NombreUsuario == nombreUsuario && u.Contrasena == hash);
    }

    public List<UsuarioVista> Listar()
    {
        using var db = DbContextFactory.Crear();
        return db.Usuarios.AsNoTracking().OrderBy(u => u.NombreUsuario)
            .Select(u => new UsuarioVista
            {
                IdUsuario = u.IdUsuario, NombreUsuario = u.NombreUsuario,
                NombreCompleto = u.NombreCompleto, Rol = u.Rol
            }).ToList();
    }

    // La contraseña llega en texto plano y se guarda cifrada
    public void Insertar(Usuario usuario, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena))
            throw new InvalidOperationException("La contraseña es obligatoria.");
        usuario.Contrasena = Seguridad.Hash(contrasena);
        Validador.Validar(usuario);
        using var db = DbContextFactory.Crear();
        try { db.Usuarios.Add(usuario); db.SaveChanges(); }
        catch (DbUpdateException)
        { throw new InvalidOperationException("No se pudo guardar. Verifique que el nombre de usuario no esté repetido."); }
    }

    // Si nuevaContrasena viene vacía, se conserva la anterior
    public void Actualizar(Usuario usuario, string? nuevaContrasena)
    {
        using var db = DbContextFactory.Crear();
        var existente = db.Usuarios.Find(usuario.IdUsuario)
            ?? throw new InvalidOperationException("El usuario no existe.");

        existente.NombreUsuario = usuario.NombreUsuario;
        existente.NombreCompleto = usuario.NombreCompleto;
        existente.Rol = usuario.Rol;
        if (!string.IsNullOrWhiteSpace(nuevaContrasena))
            existente.Contrasena = Seguridad.Hash(nuevaContrasena);

        Validador.Validar(existente);
        try { db.SaveChanges(); }
        catch (DbUpdateException)
        { throw new InvalidOperationException("No se pudo actualizar. Verifique que el nombre de usuario no esté repetido."); }
    }

    public void Eliminar(int id)
    {
        using var db = DbContextFactory.Crear();
        var u = db.Usuarios.Find(id);
        if (u == null) return;
        try { db.Usuarios.Remove(u); db.SaveChanges(); }
        catch (DbUpdateException)
        { throw new InvalidOperationException("No se puede eliminar: el usuario tiene ventas asociadas."); }
    }
}
