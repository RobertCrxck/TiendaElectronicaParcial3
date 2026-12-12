using Microsoft.EntityFrameworkCore;
namespace TiendaElectronica.Infrastructure.Data;

public static class DbContextFactory
{
    // SQL Server en Docker (contenedor sqltienda, puerto 1433)
    public const string ConnectionString =
        "Server=localhost,1433;Database=TiendaElectronicaP3DB;User Id=sa;Password=Tienda_2026;TrustServerCertificate=True;";

    public static TiendaDbContext Crear()
    {
        var options = new DbContextOptionsBuilder<TiendaDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;
        return new TiendaDbContext(options);
    }
}
