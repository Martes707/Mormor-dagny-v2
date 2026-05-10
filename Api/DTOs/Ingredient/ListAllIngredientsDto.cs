namespace Api.DTOs.Ingredient;

public class ListAllIngredientsDto
{
    public required string IngredientName { get; set; }
    public required string SupplierName { get; set; }
    public decimal Price { get; set; }
}
