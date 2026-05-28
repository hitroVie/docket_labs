var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    Directory.CreateDirectory("logs");

    var text = $"Current time: {DateTime.Now}";
    File.AppendAllText("logs/log.txt", $"Request at {DateTime.Now}\n");

    return text;
});

app.Run();