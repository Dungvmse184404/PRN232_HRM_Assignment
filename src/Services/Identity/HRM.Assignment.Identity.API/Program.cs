using HRM.Assignment.Identity.Application;
using HRM.Assignment.Identity.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Application + Infrastructure composition roots.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();

app.Run();
