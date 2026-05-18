var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var products = new Dictionary<string, object>
{
    { "1", new { name = "Laptop", price = 1200 } },
    { "2", new { name = "Phone", price = 800 } }
};

app.MapGet("/info/{id}", (string id) =>
{
    return products.ContainsKey(id) ? Results.Ok(products[id]) : Results.NotFound();
});

app.Run("http://0.0.0.0:5001");