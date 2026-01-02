using large_electronics_service.Configurations;
using large_electronics_service.Data;
using large_electronics_service.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// Base config
// --------------------
builder.Configuration.AddJsonFile("appsettings.json", optional: true);

// --------------------
// Database
// --------------------
builder.Services.Configure<DatabaseOptions>(
    builder.Configuration.GetSection("app:database")
);

builder.Services.AddDbContext<LargeElectronicServiceContext>((sp, options) =>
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

// --------------------
// Config Server
// --------------------
var configServerUrl = builder.Configuration["ConfigServer:Url"] ?? "http://config-server:8050";

var appName = builder.Configuration["spring.application.name"] ?? "large-electronics-service";

if (builder.Environment.IsDevelopment())
{
    try
    {
        await SpringConfiguration.LoadAsync(
            builder.Configuration,
            appName,
            "default",
            configServerUrl
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Config server unavailable, continuing with local config. {ex.Message}"
        );
    }
}
else
{
    await SpringConfiguration.LoadAsync(
        builder.Configuration,
        appName,
        "default",
        configServerUrl
    );
}

// --------------------
// Kafka config binding
// --------------------
builder.Services.Configure<KafkaConsumerOptions>(options =>
{
    options.BootstrapServers = builder.Configuration["spring:kafka:bootstrap-servers"];
    options.GroupId = builder.Configuration["spring:kafka:group-id"];
    options.AutoOffsetReset = builder.Configuration["spring:kafka:auto-offset-reset"];
});
builder.Services.Configure<KafkaTopicOptions>(builder.Configuration.GetSection("app:topic"));
var kafkaEnabled = builder.Configuration.GetValue("spring:kafka:enabled", true);

if (kafkaEnabled)
{
    builder.Services.AddHostedService<KafkaConsumer>();
}
else
{
    Console.WriteLine("Kafka disabled for this environment");
}

// --------------------
// App services
// --------------------
builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LargeElectronicServiceContext>();
    db.Database.Migrate();
}

// --------------------
// Middleware
// --------------------
if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.RoutePrefix = "swagger"; // default, explicit for clarity
    });

}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();
