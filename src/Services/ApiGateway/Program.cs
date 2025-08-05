using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using SharedInfrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add shared infrastructure (without authentication since gateway handles it)
builder.Host.UseSharedLogging();

builder.Services.AddSharedInfrastructure(
    builder.Configuration,
    serviceName: "ApiGateway",
    includeAuthentication: true); // Gateway needs JWT validation

// Add Ocelot
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot();

// Add controllers and Swagger for documentation
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "eCommerce API Gateway",
        Version = "v1",
        Description = "Production-grade API Gateway for eCommerce Microservices"
    });
});

var app = builder.Build();

// Use shared infrastructure middleware
app.UseSharedInfrastructure();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API Gateway v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

// Use Ocelot middleware
await app.UseOcelot();

app.Run();
