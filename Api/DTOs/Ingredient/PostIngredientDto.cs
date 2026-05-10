namespace Api.DTOs.Ingredient;

public class PostIngredientDto : BaseIngredientDto
{
    public required string SupplierName { get; set; }
    public required string Name { get; set; }
}
