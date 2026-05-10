namespace Api.DTOs.Customers;

public class ListAllCustomersDto : BaseCustomerDto
{
    public required string Address { get; set; }
}
