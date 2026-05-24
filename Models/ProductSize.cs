using System.ComponentModel.DataAnnotations.Schema;

namespace WebApi.Models;
[Table("ProductSize")]
public class ProductSize
{
    public int Id { get; set; }
    [Column("sizeId")]
    public int SizeId { get; set; }
    [Column("productId")]
    public int ProductId { get; set; }
    [Column("isChecked")]
    public bool isChecked{ get; set; } = true;

    public Size? Size { get; set; }
    public Product? Product { get; set; }
}