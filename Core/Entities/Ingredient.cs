using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class Ingredient : BaseEntity
{
    public int SupplierId { get; set; }
    public required string ItemNumber { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    [ForeignKey("SupplierId")]
    public Supplier? Supplier { get; set; }
}
