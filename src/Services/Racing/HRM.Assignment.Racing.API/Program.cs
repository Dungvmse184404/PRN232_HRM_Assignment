using HRM.Assignment.Racing.Application;
using HRM.Assignment.Racing.Infrastructure;
using HRM.Assignment.Racing.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Application + Infrastructure composition roots.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();

// Apply migrations at startup (creates racing_db if needed).
await RacingDbInitializer.InitializeAsync(app.Services);

app.Run();
