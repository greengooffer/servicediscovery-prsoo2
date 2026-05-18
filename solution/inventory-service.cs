var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var inventory = new Dictionary<string, object>
{
    { "1", new { in_stock = 10 } },
    { "2", new { in_stock = 5 } }
};

app.MapGet("/inventory/{id}", (string id) =>
{
    return inventory.ContainsKey(id) ? Results.Ok(inventory[id]) : Results.NotFound();
});

app.Run("http://0.0.0.0:5002");