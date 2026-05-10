namespace Core.Entities;

public class Product : BaseEntity
{
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public decimal Weight { get; set; }
    public int PackageAmount { get; set; }
    public DateTime ProductionDate { get; set; }
    public DateTime BestByDate { get; set; }
}
