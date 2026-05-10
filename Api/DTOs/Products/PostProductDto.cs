namespace Api.DTOs.Products;

public class PostProductDto : BaseProductDto
{
    public decimal Weight { get; set; }
    public int PackageAmount { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime? BestByDate { get; set; }
}
