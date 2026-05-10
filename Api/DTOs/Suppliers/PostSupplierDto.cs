namespace Api.DTOs.Suppliers;

public class PostSupplierDto : BaseSupplierDto
{
    public required string Address { get; set; }
    public required string PostalCode { get; set; }
    public required string City { get; set; }
}
