namespace Core.Entities;

public class Order : BaseEntity
{
    public int CustomerId { get; set; }
    public required string OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public List<OrderItem> OrderItems { get; set; } = [];
}
