var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var products = new[] { new { id = 1, name = "Laptop" }, new { id = 2, name = "Mouse" } };

app.MapGet("/products", () => products);
app.MapGet("/products/{id}", (int id) => products.FirstOrDefault(p => p.id == id) ?? Results.NotFound());

app.Run("http://0.0.0.0:8081");
