using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;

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

// Add services to the container.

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

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var token = context.Request.Headers.Authorization
                    .ToString()
                    .Replace("Bearer ", "");

                var parts = token.Split('.');

                var signatureInput = Encoding.ASCII.GetBytes(
                    $"{parts[0]}.{parts[1]}");

                var expectedSignature = HMACSHA512.HashData(
                    keyBytes,
                    signatureInput);

                var actualSignature = Convert.FromBase64String(
                    parts[2]
                        .Replace('-', '+')
                        .Replace('_', '/')
                        .PadRight((parts[2].Length + 3) / 4 * 4, '='));

                var signatureMatches = CryptographicOperations.FixedTimeEquals(
                    expectedSignature,
                    actualSignature);

                Console.WriteLine($"Expected signature length: {expectedSignature.Length}");
                Console.WriteLine($"Actual signature length: {actualSignature.Length}");
                Console.WriteLine($"SIGNATURE MATCHES: {signatureMatches}");
                var tokenHandler = new JwtSecurityTokenHandler();

                try
                {
                    tokenHandler.ValidateToken(
                        token,
                        new TokenValidationParameters
                        {
                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                            ValidateIssuer = false,
                            ValidateAudience = false,
                            ValidateLifetime = false
                        },
                        out var validatedToken);

                    Console.WriteLine("MANUAL SIGNATURE VALIDATION SUCCEEDED");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"MANUAL SIGNATURE VALIDATION FAILED: {ex}");
                }

                Console.WriteLine(context.Exception);
                return Task.CompletedTask;
            }
        };

    });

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
