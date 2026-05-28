var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/notify", async () =>
{
    await Task.Delay(100);
    return Results.Ok(new { Message = "Notification sent" });
});

app.MapHealthChecks("/health");

app.Run();