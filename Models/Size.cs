using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace WebApi.Models;

[Table("Size")]
public class Size
{   [Column("SizeId")]
    public int Id { get; set; }
    [Column("SizeName")]
    public string Name { get; set; } = null!;
    
}