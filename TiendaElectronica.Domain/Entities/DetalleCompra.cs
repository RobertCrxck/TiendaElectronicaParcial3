using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaElectronica.Domain.Entities;

public class DetalleCompra
{
    [Key]
    public int IdDetalleCompra { get; set; }

    [Required]
    public int IdCompra { get; set; }
    [ForeignKey(nameof(IdCompra))]
    public Compra? Compra { get; set; }

    [Required]
    public int IdProducto { get; set; }
    [ForeignKey(nameof(IdProducto))]
    public Producto? Producto { get; set; }

    [Required]
    public int Cantidad { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioCompra { get; set; }
}
