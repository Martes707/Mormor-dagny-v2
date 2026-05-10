namespace Api.DTOs.Ingredient;

public class BaseIngredientDto
{
    public required string ItemNumber { get; set; }
    public decimal Price { get; set; }
}
