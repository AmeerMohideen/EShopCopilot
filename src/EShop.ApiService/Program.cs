using EShop.ApiService.Models;
using EShop.ApiService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductService, ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

app.MapGet("/", () => "API service is running. Navigate to /weatherforecast to see sample data.");

var products = app.MapGroup("/api/products")
    .WithTags("Products");

products.MapGet("/", async (IProductService productService) =>
{
    var allProducts = await productService.GetAllAsync();
    return TypedResults.Ok(allProducts);
});

products.MapGet("/{id:int}", async (int id, IProductService productService) =>
{
    var product = await productService.GetByIdAsync(id);
    return product is null
        ? Results.NotFound()
        : Results.Ok(product);
});

products.MapPost("/", async (Product product, IProductService productService) =>
{
    var createdProduct = await productService.CreateProductAsync(product);
    return TypedResults.Created($"/api/products/{createdProduct.Id}", createdProduct);
});

products.MapPut("/{id:int}", async (int id, Product product, IProductService productService) =>
{
    var updated = await productService.UpdateProductAsync(id, product);
    return updated
        ? Results.NoContent()
        : Results.NotFound();
});

products.MapDelete("/{id:int}", async (int id, IProductService productService) =>
{
    var deleted = await productService.DeleteProductAsync(id);
    return deleted
        ? Results.NoContent()
        : Results.NotFound();
});

app.MapDefaultEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
