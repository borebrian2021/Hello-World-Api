using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Configure JSON options if needed
builder.Services.AddControllers().AddJsonOptions(opts =>
{
    opts.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

var app = builder.Build();

app.MapGet("/hello", () => Results.Text("Hello, world!", "text/plain"));

app.MapGet("/product", () =>
{
    var product = new Product
    {
        Id = 1,
        Name = "HP Pavillion",
        Description = "RAM: 8GB; Storage: 128GB; Camera: 48MP; Display: 6.1 inches",
        Price = 1250.00m
    };

    // Loyalty points: price / 100 (integer)
    product.LoyaltyPoints = (int)(product.Price / 100);

    return Results.Json(product);
});

app.Run();


