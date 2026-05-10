using Api.DTOs.Customers;

namespace Api.DTOs.Orders;

public class ListAllOrdersDto : BaseOrderDto
{
    public required GetCustomerForOrdersDto Customer { get; set; }
    public required string OrderDate { get; set; }
    public required List<GetOrderItemDto> OrderItems { get; set; }
}
