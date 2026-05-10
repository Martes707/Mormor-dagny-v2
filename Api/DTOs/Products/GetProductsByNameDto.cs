namespace Api.DTOs.Products;

public class GetProductsByNameDto : BaseProductDto
{
    public decimal Weight { get; set; }
    public int PackageAmount { get; set; }
    public string? ProductionDate { get; set; }
    public string? BestBy { get; set; }
}
