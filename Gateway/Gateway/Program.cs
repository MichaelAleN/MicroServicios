var builder = WebApplication.CreateBuilder();
var app = builder.Build();

app.MapGet("/api/products", async () => 
    await new HttpClient().GetStringAsync("http://productservice:8081/products"));

app.MapGet("/api/customers", async () => 
    await new HttpClient().GetStringAsync("http://customerservice:8082/customers"));

app.MapGet("/api/orders", async () => 
    await new HttpClient().GetStringAsync("http://orderservice:8083/orders"));

app.Run("http://0.0.0.0:8080");