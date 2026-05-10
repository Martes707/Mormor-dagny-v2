using Api.DTOs.Orders;

namespace Api.DTOs.Customers;

public class GetCustomerByIdDto : BaseCustomerDto
{
    public required string Email { get; set; }
    public required string DeliveryAddress { get; set; }
    public required string BillingAddress { get; set; }
    public List<GetOrderDto>? Orders { get; set; }
}
