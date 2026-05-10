namespace Api.DTOs.Products;

public class BaseProductDto
{
    public required string Name { get; set; }
    public decimal Price { get; set; }
}
