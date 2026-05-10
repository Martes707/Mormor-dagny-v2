namespace Api.DTOs.Products;

public class ListProductsOrderedDto
{
    public required string ProductName { get; set; }
    public List<string>? CustomerNames { get; set; }
}
