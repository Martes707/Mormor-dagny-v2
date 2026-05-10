using Core.Entities;

namespace Core;

public class Customer : BaseEntity
{
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public required string Contact { get; set; }
    public Address? DeliveryAddress { get; set; }
    public Address? BillingAddress { get; set; }
    public List<Order>? Orders { get; set; }
}
