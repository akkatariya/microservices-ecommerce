using CartService.Data;
using CartService.Repositories;
using CartService.Services;
using Microsoft.EntityFrameworkCore;
using SharedInfrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add shared infrastructure
builder.Host.UseSharedLogging();

var connectionString = builder.Configuration.GetConnectionString("CartDb");

builder.Services.AddSharedInfrastructure(
    builder.Configuration,
    serviceName: "CartService",
    connectionString: connectionString,
    includeAuthentication: true);

// Add database context
builder.Services.AddDbContext<CartDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add HTTP client for calling other services
builder.Services.AddHttpClient<CartBusinessService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Add controllers
builder.Services.AddControllers();

// Add API explorer and Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Cart API",
        Version = "v1",
        Description = "Production-grade Cart API for eCommerce Microservices",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Development Team",
            Email = "dev@ecommerce.com"
        }
    });

    // Add JWT authentication to Swagger
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Add application services
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartBusinessService>();

var app = builder.Build();

// Use shared infrastructure middleware
app.UseSharedInfrastructure();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Cart API v1");
        options.RoutePrefix = string.Empty; // Swagger at root
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
