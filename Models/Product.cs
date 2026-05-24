using System.ComponentModel.DataAnnotations.Schema;

namespace WebApi.Models;

[Table("product")]
public class Product
{
    [Column("ProductId")]
    public int Id { get; set; }
    [Column("ProductName")]
    public string Name { get; set; } = null!;
    [Column("ProductImage")]
    public string? ImageUrl { get; set; } 
    public int Quantity {get;set;}
    public decimal Price {get;set;}
    public string Description  { get; set; } = null!;
    public byte CategoryId {get;set;}

    public List<ProductSize>? ProductSize { get; set; }
    public Category? Category {get;set;}
    // public List<Size>? Size { get; set; }

}