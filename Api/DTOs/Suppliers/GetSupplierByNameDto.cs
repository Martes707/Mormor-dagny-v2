using Api.DTOs.Ingredient;

namespace Api.DTOs.Suppliers;

public class GetSupplierByNameDto : BaseSupplierDto
{
    public required string Address { get; set; }
    public List<GetIngredientDto>? Ingredients { get; set; }
}
