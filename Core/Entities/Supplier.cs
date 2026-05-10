namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public required string Contact { get; set; }
    public required Address Address { get; set; }
    public List<Ingredient>? Ingredients { get; set; }
}
