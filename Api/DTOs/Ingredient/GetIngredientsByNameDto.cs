namespace Api.DTOs.Ingredient;

public class GetIngredientsByNameDto
{
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public required string SupplierName { get; set; }
}
