using HRM.Assignment.Prediction.Application;
using HRM.Assignment.Prediction.Infrastructure;
using HRM.Assignment.Prediction.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Application + Infrastructure composition roots.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();

// Apply migrations at startup (creates prediction_db if needed).
await PredictionDbInitializer.InitializeAsync(app.Services);

app.Run();
