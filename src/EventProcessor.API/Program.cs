using EventProcessor.Core.Interfaces;
using EventProcessor.Infrastructure.Persistence;
using EventProcessor.Infrastructure.Services;
using EventProcessor.Infrastructure.Validation;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/event-processor-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Missing connection string 'Postgres'");

builder.Services.AddSingleton<IEventValidator, EventValidator>();
builder.Services.AddSingleton<IEventRepository>(_ => new EventRepository(connectionString));
builder.Services.AddSingleton<IEventProcessingService, EventProcessingService>();
builder.Services.AddSingleton(_ => new DatabaseInitializer(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbInit = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await dbInit.InitializeAsync();
    Log.Information("Database initialized successfully");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.MapControllers();
app.Run();
