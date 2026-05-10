using System.ComponentModel.DataAnnotations;
using Api.DTOs.Customers;
using Api.DTOs.Orders;
using Core;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[Route("api/customers")]
[ApiController]
public class CustomersController(BakeryContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> ListAllCustomers()
    {
        var customers = await context.Customers
            .Select(c => new ListAllCustomersDto()
            {
                Name = c.Name,
                Contact = c.Contact,
                Phone = c.Phone,
                Address = $"{c.DeliveryAddress.AddressLine} {c.DeliveryAddress.PostalCode} {c.DeliveryAddress.City}"
            })
            .ToListAsync();

        return Ok(new { Success = true, StatusCode = 200, items = customers.Count, Data = customers });
    }

    [HttpPost]
    public async Task<ActionResult> AddCustomer(PostCustomerDto model)
    {
        Customer customer = new()
        {
            Name = model.Name,
            Phone = model.Phone,
            Email = model.Email,
            Contact = model.Contact,
            DeliveryAddress = new Address
            {
                AddressLine = model.DeliveryAddressLine,
                City = model.DeliveryAddressCity,
                PostalCode = model.DeliveryAddressPostalCode
            },
            BillingAddress = new Address
            {
                AddressLine = model.BillingAddressLine ?? model.DeliveryAddressLine,
                City = model.BillingAddressCity ?? model.DeliveryAddressCity,
                PostalCode = model.BillingAddressPostalCode ?? model.DeliveryAddressPostalCode
            }
        };

        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        return StatusCode(201);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> FindCustomer(int id)
    {
        var customer = await context.Customers
        .Where(c => c.Id == id)
        .Select(c => new GetCustomerByIdDto()
        {
            Name = c.Name,
            Contact = c.Contact,
            Phone = c.Phone,
            Email = c.Email,
            DeliveryAddress = $"{c.DeliveryAddress.AddressLine} {c.DeliveryAddress.PostalCode} {c.DeliveryAddress.City}",
            BillingAddress = $"{c.BillingAddress.AddressLine} {c.BillingAddress.PostalCode} {c.BillingAddress.City}",
            Orders = c.Orders.Select(o => new GetOrderDto
            {
                OrderNumber = o.OrderNumber
            }).ToList()
        })
        .FirstOrDefaultAsync();

        return Ok(new { Success = true, StatusCode = 200, Items = 1, PreviousOrders = customer.Orders.Count(), Data = customer });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateContact(int id, PutCustomerDto customer)
    {
        Customer customerToUpdate = await context.Customers.FindAsync(id);
        if (customerToUpdate is null) return NotFound();

        if (customer.Contact is not null)
        {
            customerToUpdate.Contact = customer.Contact;
        }
        if (customer.Email is not null)
        {
            customerToUpdate.Email = customer.Email;
        }
        if (customer.Phone is not null)
        {
            customerToUpdate.Phone = customer.Phone;
        }

        await context.SaveChangesAsync();

        return NoContent();
    }
}
