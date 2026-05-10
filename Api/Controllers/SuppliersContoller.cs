using Api.DTOs.Ingredient;
using Api.DTOs.Suppliers;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/suppliers")]
public class SuppliersContoller(BakeryContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> ListAllSuppliers()
    {
        var suppliers = await context.Suppliers
                  .Select(s => new ListAllSuppliersDto()
                  {
                      Name = s.Name,
                      Phone = s.Phone,
                      Email = s.Email,
                      Contact = s.Contact,
                      Address = s.Address.AddressLine + " " + s.Address.PostalCode + " " + s.Address.City
                  })
                  .ToListAsync();
        return Ok(new { Success = true, StatusCode = 200, Items = suppliers.Count, Data = suppliers });
    }
    [HttpPost]
    public async Task<ActionResult> AddSupplier(PostSupplierDto model)
    {
        Supplier supplier = new()
        {
            Name = model.Name,
            Phone = model.Phone,
            Email = model.Email,
            Contact = model.Contact,
            Address = new Address
            {
                AddressLine = model.Address,
                PostalCode = model.PostalCode,
                City = model.City
            }
        };

        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();
        return StatusCode(201, supplier);
    }
    [HttpGet("search/{name}")]
    public async Task<ActionResult> FindSuppliers(string name)
    {
        var suppliers = await context.Suppliers
        .Where(s => s.Name.ToLower().Trim() == name.ToLower().Trim())
        .Select(s => new GetSupplierByNameDto()
        {
            Name = s.Name,
            Address = $"{s.Address.AddressLine} {s.Address.PostalCode} {s.Address.City}",
            Phone = s.Phone,
            Email = s.Email,
            Contact = s.Contact,
            Ingredients = s.Ingredients.Select(i => new GetIngredientDto
            {
                Name = i.Name,
                Price = i.Price,
                ItemNumber = i.ItemNumber
            }).ToList()
        })
        .ToListAsync();

        return Ok(new { Success = true, StatusCode = 200, Items = 1, Data = suppliers });
    }
}
