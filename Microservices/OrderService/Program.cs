using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

var redis = ConnectionMultiplexer.Connect("redis:6379");
builder.Services.AddSingleton(redis.GetDatabase());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/orders", async (Order order, IDatabase redis) =>
{
    var orderId = Guid.NewGuid().ToString();
    await redis.StringSetAsync($"order:{orderId}", System.Text.Json.JsonSerializer.Serialize(order));

    return Results.Ok(new { OrderId = orderId, Status = "Created" });
});

app.MapHealthChecks("/health");

app.Run();

record Order(string ProductName, int Quantity);