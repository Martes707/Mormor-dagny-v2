using System.IO;
using System.Text.Json;
using Core.Entities;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Infrastructure.Data;

public class SeedDatabase
{
    private static readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // public async Task InitDb(WebApplication app)
    // {
    //     using var scope = app.Services.CreateScope();
    //     var context = scope.ServiceProvider.GetRequiredService<BakeryContext>();

    //     context.Database.Migrate();

    //     await SeedSuppliers(context);
    //     await SeedIngredients(context);
    // }

    public static async Task SeedSuppliers(BakeryContext context)
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Data", "Json");
        if (context.Suppliers.Any()) return;

        var json = File.ReadAllText($"{root}/suppliers.json");
        var suppliers = JsonSerializer.Deserialize<List<Supplier>>(json, options);

        if (suppliers is not null && suppliers.Count > 0)
        {
            await context.Suppliers.AddRangeAsync(suppliers);
            await context.SaveChangesAsync();
        }
    }
    public static async Task SeedIngredients(BakeryContext context)
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Data", "Json");
        if (context.Ingredients.Any()) return;

        var json = File.ReadAllText($"{root}/ingredients.json");
        var ingredients = JsonSerializer.Deserialize<List<Ingredient>>(json, options);

        if (ingredients is not null && ingredients.Count > 0)
        {
            await context.Ingredients.AddRangeAsync(ingredients);
            await context.SaveChangesAsync();
        }
    }
}
