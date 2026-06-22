var builder = WebApplication.CreateBuilder(args);

// --- YARP reverse proxy (enable after adding the Yarp.ReverseProxy package) ---
// builder.Services.AddReverseProxy()
//     .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapGet("/", () => "HRM Assignment API Gateway");
app.MapGet("/health", () => Results.Ok(new { service = "gateway", status = "healthy" }));

// app.MapReverseProxy();

app.Run();
