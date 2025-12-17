using high_value_service.Configurations;
using high_value_service.Data;
using high_value_service.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DatabaseOptions>(
    builder.Configuration.GetSection("app:database")
);
builder.Services.AddDbContext<HighValueServiceContext>((sp, options) =>
{
    var dbOptions = sp.GetRequiredService<IOptions<DatabaseOptions>>().Value;

    var connectionString =
        $"Host={dbOptions.Host};" +
        $"Port={dbOptions.Port};" +
        $"Database={dbOptions.Name};" +
        $"Username={dbOptions.Username};" +
        $"Password={dbOptions.Password}";

    options.UseNpgsql(connectionString);
});

builder.Configuration.AddJsonFile("appsettings.json", optional: true);
var configServerUrl = builder.Configuration["ConfigServer:Url"] ?? "http://localhost:8050";
var appName = builder.Configuration["spring.application.name"] ?? "high-value-service";

await SpringConfigLoader.LoadAsync(
    builder.Configuration,
    appName: appName,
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
builder.Services.AddScoped<ITransactionService, TransactionService>();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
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
