using HRM.Assignment.Catalog.Application;
using HRM.Assignment.Catalog.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Application + Infrastructure composition roots.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();

app.Run();
