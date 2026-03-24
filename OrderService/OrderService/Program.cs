var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var orders = new[] 
{ 
    new { id = 1, total = 100 }, 
    new { id = 2, total = 50 } 
};

app.MapGet("/orders", () => orders);
app.MapGet("/orders/{id}", (int id) => 
    orders.FirstOrDefault(o => o.id == id) ?? Results.NotFound());

app.Run("http://0.0.0.0:8083");