using high_value_service.Configurations;
using high_value_service.Services;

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
// Bind Kafka consumer config
builder.Services.Configure<KafkaConsumerOptions>(options =>
{
    options.BootstrapServers = builder.Configuration["spring:kafka:bootstrap-servers"];
    options.GroupId = builder.Configuration["spring:kafka:consumer:group-id"];
    options.AutoOffsetReset = builder.Configuration["spring:kafka:consumer:auto-offset-reset"];
});

// Bind topics
builder.Services.Configure<KafkaTopicOptions>(
    builder.Configuration.GetSection("app:topic")
);

// Register Kafka consumer service
builder.Services.AddHostedService<KafkaConsumer>();
builder.Services.AddControllers();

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
