using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using projact.BLL;
using projact.DAL;
using projact.Services;
using projact.Middleware;
using Serilog; // Adding Serilog library for advanced log management

var builder = WebApplication.CreateBuilder(args);

// --- Serilog Configuration - Managing system operations logging ---
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information() // Setting minimum detail level (Information and above)
    .WriteTo.Console()          // Printing logs to Output window in Visual Studio
    .WriteTo.File("Logs/auction_log-.txt", rollingInterval: RollingInterval.Day) // Saving to text file that rotates daily
    .CreateLogger();

// Replacing .NET's built-in logging mechanism with professional Serilog
builder.Host.UseSerilog();

// --- Swagger Configuration - Creating visual API documentation including JWT support ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Chinese Sale API", Version = "v1" });

    // Configuring security mechanism in Swagger so we can enter Token
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter the Token only (the system will add 'Bearer' automatically)"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

// --- Controllers Configuration and JSON processing ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Disabling camelCase conversion to match variable names in Angular
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        // Preventing infinite loops in case of circular relationships between DB tables
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        options.JsonSerializerOptions.MaxDepth = 64;
    });

// --- Dependency Injection for project layers ---
// Every time a controller requests a Service, the system will create a new instance for the request (Scoped)
builder.Services.AddScoped<IDonatorDal, DonatorDal>();
builder.Services.AddScoped<IDonatorService, DonatorService>();
builder.Services.AddScoped<ICustomerDal, CustomerDal>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IPurchasesDal, PurchasesDal>();
builder.Services.AddScoped<IPurchasesService, PurchasesService>();
builder.Services.AddScoped<IGiftDal, GiftDal>();
builder.Services.AddScoped<IGiftService, GiftService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<IRaffleService, RaffleService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// --- AutoMapper Configuration - for automatic conversion between Entities and DTOs ---
builder.Services.AddAutoMapper(typeof(Program));

// --- Database connection (SQL Server) ---
builder.Services.AddDbContext<ProjectDbContext>(options =>
   options.UseSqlServer(builder.Configuration.GetConnectionString("home")));

// --- Authentication Configuration using JWT ---
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, // Check that token came from authorized server
            ValidateAudience = true, // Check that token is intended for our site
            ValidateLifetime = true, // Check that token is still valid
            ValidateIssuerSigningKey = true, // Check that digital signature is valid
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "DefaultSecretKeyForSafety123!")
            )
        };
    });

// --- Authorization and CORS Configuration ---
builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        // Allows Angular application to access API without browser blocking
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProjectDbContext>();
    db.Database.Migrate();
}

// --- Middleware for global error handling (catches errors and logs them) ---
app.UseMiddleware<GlobalErrorHandlingMiddleware>();

app.UseCors(); // Activating CORS policy

// Development environment settings (Swagger)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Chinese Sale API V1");
    });
}

app.UseHttpsRedirection();

// Important: Authentication (who are you?) must come before Authorization (what are you allowed to do?)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers(); // Mapping routes to controllers

app.Run(); // Starting the server