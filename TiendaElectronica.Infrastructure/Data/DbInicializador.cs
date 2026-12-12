using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Security;
namespace TiendaElectronica.Infrastructure.Data;

public static class DbInicializador
{
    public static void Inicializar()
    {
        using var db = DbContextFactory.Crear();
        db.Database.EnsureCreated();

        if (!db.Usuarios.Any())
        {
            db.Usuarios.Add(new Usuario
            {
                NombreUsuario = "admin",
                Contrasena = Seguridad.Hash("admin123"),
                NombreCompleto = "Administrador del sistema",
                Rol = "Administrador"
            });
        }

        if (!db.Categorias.Any())
        {
            db.Categorias.AddRange(
                new Categoria { Nombre = "Celulares", Descripcion = "Teléfonos inteligentes" },
                new Categoria { Nombre = "Laptops", Descripcion = "Computadoras portátiles" },
                new Categoria { Nombre = "Audio", Descripcion = "Audífonos y bocinas" });
        }

        if (!db.Marcas.Any())
        {
            db.Marcas.AddRange(
                new Marca { Nombre = "Samsung", PaisOrigen = "Corea del Sur" },
                new Marca { Nombre = "Apple", PaisOrigen = "Estados Unidos" },
                new Marca { Nombre = "Sony", PaisOrigen = "Japón" },
                new Marca { Nombre = "HP", PaisOrigen = "Estados Unidos" });
        }

        if (!db.Proveedores.Any())
        {
            db.Proveedores.Add(new Proveedor { Nombre = "Distribuidora Tecno SV", Telefono = "2600-0000", Correo = "ventas@example.com" });
        }

        if (!db.Clientes.Any())
        {
            db.Clientes.AddRange(
                new Cliente { Nombre = "Consumidor", Apellido = "Final" },
                new Cliente { Nombre = "María", Apellido = "López", Telefono = "7000-0000" });
        }

        db.SaveChanges();

        // Productos de ejemplo para poder probar ventas, compras e inventario
        if (!db.Productos.Any())
        {
            int cel = db.Categorias.First(c => c.Nombre == "Celulares").IdCategoria;
            int lap = db.Categorias.First(c => c.Nombre == "Laptops").IdCategoria;
            int aud = db.Categorias.First(c => c.Nombre == "Audio").IdCategoria;
            int sam = db.Marcas.First(m => m.Nombre == "Samsung").IdMarca;
            int app = db.Marcas.First(m => m.Nombre == "Apple").IdMarca;
            int son = db.Marcas.First(m => m.Nombre == "Sony").IdMarca;
            int hp = db.Marcas.First(m => m.Nombre == "HP").IdMarca;

            db.Productos.AddRange(
                new Producto { Codigo = "P-001", Nombre = "Galaxy A15", Precio = 189.99m, Stock = 12, IdCategoria = cel, IdMarca = sam },
                new Producto { Codigo = "P-002", Nombre = "iPhone 13", Precio = 599.00m, Stock = 5, IdCategoria = cel, IdMarca = app },
                new Producto { Codigo = "P-003", Nombre = "Laptop HP 15", Precio = 449.50m, Stock = 8, IdCategoria = lap, IdMarca = hp },
                new Producto { Codigo = "P-004", Nombre = "Audífonos WH-CH520", Precio = 49.99m, Stock = 20, IdCategoria = aud, IdMarca = son },
                new Producto { Codigo = "P-005", Nombre = "Bocina portátil", Precio = 29.99m, Stock = 3, IdCategoria = aud, IdMarca = son });
            db.SaveChanges();
        }
    }
}
