using Core.Entities;

namespace Api.DTOs.Orders;

public class PostOrderDto
{
    public int CustomerId { get; set; }
    public required List<OrderItemDto> OrderItems { get; set; }
}
