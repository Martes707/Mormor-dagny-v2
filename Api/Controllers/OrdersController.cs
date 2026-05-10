using Api.DTOs.Customers;
using Api.DTOs.Orders;
using Core;
using Core.Entities;
using Humanizer;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[Route("api/orders")]
[ApiController]
public class OrdersController(BakeryContext context) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> AddOrder(PostOrderDto model)
    {
        try
        {
            Customer customer = await context.Customers.FindAsync(model.CustomerId);
            if (customer is null) return BadRequest("Kunden existerar inte!");

            List<OrderItem> orderItems = [];
            foreach (var item in model.OrderItems)
            {
                Product product = await context.Products.FindAsync(item.ProductId);
                OrderItem orderItem = new()
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price,
                    Sum = item.Quantity * product.Price,
                    Product = product
                };

                orderItems.Add(orderItem);
            }

            Order order = new()
            {
                CustomerId = customer.Id,
                OrderNumber = Guid.NewGuid().ToString(),
                OrderDate = DateTime.Now,
                OrderItems = orderItems
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return StatusCode(500, "Något gick fel med ordern...");
        }

        return StatusCode(201);
    }

    [HttpGet]
    public async Task<ActionResult> ListAllOrders()
    {
        var orders = await context.Orders
            .Select(o => new ListAllOrdersDto()
            {
                OrderNumber = o.OrderNumber,
                Customer = context.Customers
                    .Where(c => c.Id == o.CustomerId)
                    .Select(c => new GetCustomerForOrdersDto()
                    {
                        Name = c.Name,
                        Contact = c.Contact,
                        Phone = c.Phone,
                        Email = c.Email,
                        DeliveryAddress = $"{c.DeliveryAddress.AddressLine} {c.DeliveryAddress.PostalCode} {c.DeliveryAddress.City}",
                        BillingAddress = $"{c.BillingAddress.AddressLine} {c.BillingAddress.PostalCode} {c.BillingAddress.City}"
                    }).FirstOrDefault(),

                OrderDate = o.OrderDate.ToShortDateString(),

                OrderItems = o.OrderItems.Select(i => new GetOrderItemDto
                {
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    Sum = i.Sum
                }).ToList()
            })
            .ToListAsync();

        return Ok(new { Success = true, StatusCode = 200, Items = orders.Count, Data = orders });
    }

    [HttpGet("search/{key}")]
    public async Task<ActionResult> FindOrder(string key)
    {
        DateTime.TryParse(key, out var date);

        var orders = await context.Orders
            .Where(o => o.OrderNumber == key || o.OrderDate.Date == date.Date)
            .Select(o => new ListAllOrdersDto()
            {
                OrderNumber = o.OrderNumber,
                Customer = context.Customers
                    .Where(c => c.Id == o.CustomerId)
                    .Select(c => new GetCustomerForOrdersDto()
                    {
                        Name = c.Name,
                        Contact = c.Contact,
                        Phone = c.Phone,
                        Email = c.Email,
                        DeliveryAddress = $"{c.DeliveryAddress.AddressLine} {c.DeliveryAddress.PostalCode} {c.DeliveryAddress.City}",
                        BillingAddress = $"{c.BillingAddress.AddressLine} {c.BillingAddress.PostalCode} {c.BillingAddress.City}"
                    }).FirstOrDefault(),

                OrderDate = o.OrderDate.ToShortDateString(),

                OrderItems = o.OrderItems.Select(i => new GetOrderItemDto
                {
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    Sum = i.Sum
                }).ToList()
            })
            .ToListAsync();

        return Ok(new { Success = true, StatusCode = 200, Items = orders.Count, Data = orders });
    }
}
