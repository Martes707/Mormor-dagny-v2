using Api.DTOs.Ingredient;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[Route("api/ingredients")]
[ApiController]
public class IngredientsController(BakeryContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> ListAllIngredients()
    {
        var ingredients = await context.Ingredients
            .Select(i => new ListAllIngredientsDto()
            {
                IngredientName = i.Name,
                Price = i.Price,
                SupplierName = i.Supplier.Name
            })
            .ToListAsync();

        return Ok(new { Success = true, StatusCode = 200, Items = ingredients.Count, Data = ingredients });
    }
    [HttpPost]
    public async Task<ActionResult> AddIngredient(PostIngredientDto ingredient)
    {
        Supplier supplier = await context.Suppliers.FirstOrDefaultAsync(
            s => s.Name.ToLower().Trim() == ingredient.SupplierName.ToLower().Trim()) ?? throw new Exception("Kunde inte hitta leverantören");

        Ingredient item = new()
        {
            ItemNumber = ingredient.ItemNumber,
            Name = ingredient.Name,
            Price = ingredient.Price,
            Supplier = supplier
        };

        context.Ingredients.Add(item);
        await context.SaveChangesAsync();
        return StatusCode(201);
    }

    [HttpGet("search/{name}")]
    public async Task<ActionResult> FindIngredients(string name)
    {
        var ingredients = await context.Ingredients
        .Where(i => i.Name.ToLower().Trim() == name.ToLower().Trim())
        .Select(i => new GetIngredientsByNameDto()
        {
            Name = i.Name,
            Price = i.Price,
            SupplierName = i.Supplier.Name
        })
        .ToListAsync();

        return Ok(new { Success = true, StatusCode = 200, Items = 1, Data = ingredients });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdatePrice(int id, PutIngredientDto ingredient)
    {
        Ingredient ingredientToUpdate = await context.Ingredients.FindAsync(id);
        if (ingredientToUpdate is null) return NotFound();

        ingredientToUpdate.Price = ingredient.Price;

        await context.SaveChangesAsync();

        return NoContent();
    }
}

