using high_value_service.Configurations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Configuration.AddJsonFile("appsettings.json", optional: true);
var configServerUrl = builder.Configuration["ConfigServer:Url"] ?? "http://localhost:8050";

await SpringConfigLoader.LoadAsync(
    builder.Configuration,
    appName: "high-value-service",
    profile: "default",
    configServerUrl
);

builder.Services.AddControllers();
var inputTopic = builder.Configuration["app:topic:input"];
var threshold = builder.Configuration["app:rule:threshold:amount"];
var flag = builder.Configuration["app:topic:flagged"];

Console.WriteLine("==== SPRING CONFIG TEST ====");
Console.WriteLine($"INPUT TOPIC   = {inputTopic}");
Console.WriteLine($"THRESHOLD     = {threshold}");
Console.WriteLine($"FLAG     = {flag}");
Console.WriteLine("============================");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
