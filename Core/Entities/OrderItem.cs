namespace Core.Entities;

public class OrderItem : BaseEntity
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Sum { get; set; }
    public required Product Product { get; set; }
}
