using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddHttpClient();

var app = builder.Build();

// ✅ Композитний endpoint (Aggregation)
app.MapGet("/api/v1/product/full_info/{id}", async (string id, IHttpClientFactory factory) =>
{
    var client = factory.CreateClient();

    var productTask = client.GetStringAsync($"http://product-service:5001/info/{id}");
    var inventoryTask = client.GetStringAsync($"http://inventory-service:5002/inventory/{id}");

    await Task.WhenAll(productTask, inventoryTask);

    var product = JsonSerializer.Deserialize<JsonElement>(productTask.Result);
    var inventory = JsonSerializer.Deserialize<JsonElement>(inventoryTask.Result);

    var result = new
    {
        id = id,
        name = product.GetProperty("name").GetString(),
        price = product.GetProperty("price").GetInt32(),
        in_stock = inventory.GetProperty("in_stock").GetInt32()
    };

    return Results.Ok(result);
});

app.MapReverseProxy();

app.Run("http://0.0.0.0:5000");