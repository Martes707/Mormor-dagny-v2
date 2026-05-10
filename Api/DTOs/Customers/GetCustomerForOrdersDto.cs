namespace Api.DTOs.Customers;

public class GetCustomerForOrdersDto : BaseCustomerDto
{
    public required string Email { get; set; }
    public required string DeliveryAddress { get; set; }
    public required string BillingAddress { get; set; }
}
