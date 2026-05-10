namespace Api.DTOs.Customers;

public class PostCustomerDto : BaseCustomerDto
{
    public required string Email { get; set; }
    public required string DeliveryAddressLine { get; set; }
    public required string DeliveryAddressPostalCode { get; set; }
    public required string DeliveryAddressCity { get; set; }
    public string? BillingAddressLine { get; set; }
    public string? BillingAddressPostalCode { get; set; }
    public string? BillingAddressCity { get; set; }
}
