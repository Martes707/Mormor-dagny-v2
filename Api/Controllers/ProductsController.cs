using Api.DTOs.Products;
using Core;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[Route("api/products")]
[ApiController]
public class ProductsController(BakeryContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> ListAllProducts()
    {
        var Products = await context.Products
            .Select(p => new ListAllProductsDto()
            {
                Name = p.Name,
                Price = p.Price,
                Weight = p.Weight
            })
            .ToListAsync();

        return Ok(new { Success = true, StatusCode = 200, Items = Products.Count, Data = Products });
    }
    [HttpPost]
    public async Task<ActionResult> AddProducts(PostProductDto product)
    {
        Product item = new()
        {
            Name = product.Name,
            Price = product.Price,
            Weight = product.Weight,
            PackageAmount = product.PackageAmount,
            ProductionDate = product.ProductionDate ?? DateTime.Today,
            BestByDate = product.BestByDate ?? DateTime.Today.AddDays(7)
        };

        context.Products.Add(item);
        await context.SaveChangesAsync();
        return StatusCode(201);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> ListProductsOrdered(int id)
    {
        Product product = await context.Products.FindAsync(id);
        if (product is null) return BadRequest("Produkten existerar inte!");

        ListProductsOrderedDto productsOrdered = new()
        {
            ProductName = product.Name,
            CustomerNames = []
        };

        var orders = await context.Orders
            .Include(o => o.OrderItems)
            .ToListAsync();

        foreach (var order in orders)
        {
            foreach (var item in order.OrderItems)
            {
                if (item.ProductId == product.Id)
                {
                    var customer = await context.Customers.FindAsync(order.CustomerId);
                    if (!productsOrdered.CustomerNames.Contains(customer.Name))
                    {
                        productsOrdered.CustomerNames.Add(customer.Name);
                    }
                }
            }
        }

        return Ok(new { Success = true, StatusCode = 200, Items = 1, Data = productsOrdered });
    }

    [HttpGet("search/{name}")]
    public async Task<ActionResult> FindProducts(string name)
    {
        var products = await context.Products
        .Where(p => p.Name.ToLower().Trim() == name.ToLower().Trim())
        .Select(p => new GetProductsByNameDto()
        {
            Name = p.Name,
            Price = p.Price,
            Weight = p.Weight,
            PackageAmount = p.PackageAmount,
            ProductionDate = p.ProductionDate.ToShortDateString(),
            BestBy = p.BestByDate.ToShortDateString()
        })
        .ToListAsync();

        return Ok(new { Success = true, StatusCode = 200, Items = 1, Data = products });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdatePrice(int id, PutProductDto product)
    {
        Product productToUpdate = await context.Products.FindAsync(id);
        if (productToUpdate is null) return NotFound();

        productToUpdate.Price = product.Price;

        await context.SaveChangesAsync();

        return NoContent();
    }

}

