var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var customers = new[] 
{ 
    new { id = 1, name = "Juan" }, 
    new { id = 2, name = "María" } 
};

app.MapGet("/customers", () => customers);
app.MapGet("/customers/{id}", (int id) => 
    customers.FirstOrDefault(c => c.id == id) ?? Results.NotFound());

app.Run("http://0.0.0.0:8082");