using Forum.Infrastructure;
using Forum.Infrastructure.Auth;
using Forum.Application;
using Forum.Application.Interfaces;
using Forum.Web.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Infrastructure.Auth;

// Creates the WebApplication builder, which wires up configuration
// (appsettings.json, environment variables, command-line args) and
// prepares the DI service collection.
var builder = WebApplication.CreateBuilder(args);

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database - SQLite via Entity Framework Core
var dbPath = Path.Combine(AppContext.BaseDirectory, "forum.db");
builder.Services.AddDbContext<ForumDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Identity (User / Role management)
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredLength = 6;      
    options.User.RequireUniqueEmail = true;   
})
.AddRoles<IdentityRole<Guid>>()
.AddEntityFrameworkStores<ForumDbContext>()
.AddDefaultTokenProviders();

// JWT Bearer Authentication
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

var jwtSection = builder.Configuration.GetSection("Jwt");

var keyBytes = Encoding.UTF8.GetBytes(jwtSection["Key"] ?? "dev-secret-key-change-in-prod-32-bytes-minimum!!");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;

        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,                          
            ValidateAudience = true,                        
            ValidateIssuerSigningKey = true,               
            ValidIssuer = jwtSection["Issuer"],           
            ValidAudience = jwtSection["Audience"],       
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes) 
        };
    });

// JWT Token Service
builder.Services.AddScoped<IJwtService, JwtTokenService>();

// Forum.Application layer (MediatR + FluentValidation)
builder.Services.AddApplication();

// Forum.Infrastructure layer (Repositories, DbContext helpers)
builder.Services.AddInfrastructure();

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});

// CORS - Cross-Origin Resource Sharing
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:7154", "http://localhost:5106")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Builds the application
var app = builder.Build();

// Database seeding
await DataSeeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware pipeline
app.UseMiddleware<Forum.Web.Middleware.ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// Endpoint mapping - each call registers route groups
app.MapCategoryEndpoints();
app.MapDiscussionThreadEndpoints();
app.MapPostEndpoints();
app.MapCommentEndpoints();
app.MapAuthEndpoints();
app.MapAdminEndpoints();
app.MapVoteEndpoints();

// Starts the server
app.Run();

