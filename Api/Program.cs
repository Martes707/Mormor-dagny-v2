using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BakeryContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("sqlite"));
});

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapControllers();

try
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<BakeryContext>();
    await context.Database.MigrateAsync();
    await SeedDatabase.SeedSuppliers(context);
    await SeedDatabase.SeedIngredients(context);

}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

app.Run();
