using Application;
using Application.AuthApp.IServices;
using Application.AuthApp.Services;
using Application.GeneticsApp.GeneManagers;
using Application.GeneticsApp.GeneServices;
using Application.GeneticsApp.IGeneRepos;
using Application.GeneticsApp.IGeneServices;
using Application.UserApp.IRepos;
using Application.UserApp.IServices;
using Application.UserApp.Services;
using Infrastructure;
using Infrastructure.Persistence;
using Infrastructure.Repositories.GeneticsRepos;
using Infrastructure.Repositories.UserRepos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<NetEquusDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var signingKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException("JWT Signing Key is missing.");

var keyBytes = Convert.FromBase64String(signingKey);

var fingerprint = Convert.ToHexString(
    SHA256.HashData(keyBytes));

Console.WriteLine($"JWT key fingerprint: {fingerprint}");

// Controllers & OpenAPI
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IUserCrudService, UserCrudService>();
builder.Services.AddScoped<IUserGetService, UserGetService>();
builder.Services.AddScoped<IUserManagerService, UserManagerService>();
builder.Services.AddScoped<IUserCrudRepository, UserCrudRepository>();
builder.Services.AddScoped<IUserGetRepository, UserGetRepository>();
builder.Services.AddScoped<IUserValidationRepository, UserValidationRepository>();

builder.Services.AddScoped<IEmailValidationService, EmailValidationService>();
builder.Services.AddScoped<IPasswordValidationService, PasswordValidationService>();
builder.Services.AddScoped<IValidationManagerService, ValidationManagerService>();

builder.Services.AddScoped<IJWTService, JWTService>();
builder.Services.AddScoped<ILogInService, LogInService>();
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();

builder.Services.AddScoped<IGeneDefinitionRepository, GeneDefinitionRepository>();
builder.Services.AddScoped<IGeneDefinitionsService, GeneDefinitionService>();
builder.Services.AddScoped<IGeneDefinitionManager, GeneDefinitionManager>();

builder.Services.AddScoped<IJWTService, JWTService>();
builder.Services.AddScoped<ILogInService, LogInService>();
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowUI", policy =>
    {
        policy.WithOrigins("https://localhost:7298", "http://localhost:5299")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


// Authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });



// Add services to the container.
builder.Services.AddAuthorization();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
