# Tienda Electrónica - Parcial III
Arquitectura N-Capas: Domain (entidades), Infrastructure (DAL: DbContext/EF Core), Business (servicios), WinForms (presentación).
Entity Framework Core (code first) sobre SQL Server en Docker.

    docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Tienda_2026" -p 1433:1433 --name sqltienda -d mcr.microsoft.com/mssql/server:2022-latest

La base TiendaElectronicaP3DB se crea sola al ejecutar (con datos de ejemplo).
Usuario inicial: admin / admin123

Formularios: Catálogos (Categorías, Marcas, Productos, Proveedores, Clientes, Usuarios) y Operaciones (Ventas con detalle, Compras con detalle, Inventario con kardex).
