using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaElectronica.Domain.Entities;

public class Compra
{
    [Key]
    public int IdCompra { get; set; }

    [Required]
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Required]
    [Column(TypeName = "decimal(12,2)")]
    public decimal Total { get; set; }

    [Required]
    public int IdProveedor { get; set; }
    [ForeignKey(nameof(IdProveedor))]
    public Proveedor? Proveedor { get; set; }

    [Required]
    public int IdUsuario { get; set; }
    [ForeignKey(nameof(IdUsuario))]
    public Usuario? Usuario { get; set; }

    public ICollection<DetalleCompra> Detalles { get; set; } = new List<DetalleCompra>();
}
