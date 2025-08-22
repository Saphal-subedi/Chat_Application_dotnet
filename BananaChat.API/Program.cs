using BananaChat.API.DTOs;
using BananaChat.API.Endpoints;
using BananaChat.API.Extensions;
using BananaChat.API.Hubs;
using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Authentication.Auth;
using BananaChat.API.Services.Authentication.Email;
using BananaChat.API.Services.Authentication.Jwt;
using BananaChat.API.Services.Authentication.Otp;
using BananaChat.API.Services.Authentication.Password;
using BananaChat.API.Services.Messages;
using BananaChat.API.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add environment variables support
builder.Configuration.AddEnvironmentVariables();

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/bananachat-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add SignalR
builder.Services.AddSignalR();

// Add Entity Framework
builder.Services.AddDbContext<BananaChatDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();

// Add Services
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMessageService, MessageService>();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

// Add application services (includes encryption services)
builder.Services.AddApplicationServices(builder.Configuration);

// Configure JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (!string.IsNullOrEmpty(jwtSecret))
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            // Configure SignalR to use JWT tokens
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chathub"))
                    {
                        context.Token = accessToken;
                    }
                    return Task.CompletedTask;
                }
            };
        });

    builder.Services.AddAuthorization();
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add authentication and authorization middleware
if (!string.IsNullOrEmpty(jwtSecret))
{
    app.UseAuthentication();
    app.UseAuthorization();
}

// Map SignalR hub
app.MapHub<ChatHub>("/chathub");

// Map endpoints
app.MapAuthEndpoints();
app.MapFriendEndpoints();
app.MapUserEndpoints();
app.MapMessageEndpoints();

// Add email test endpoint, only in development
if (app.Environment.IsDevelopment())
{
    app.MapPost("/test-email", async ([FromBody] TestEmailRequest req, IEmailService emailService) =>
    {
        try
        {
            if (string.IsNullOrWhiteSpace(req.ToEmail))
                return Results.BadRequest("Recipient email (toEmail) is required.");
            if (string.IsNullOrWhiteSpace(req.Subject))
                return Results.BadRequest("Subject is required.");
            if (string.IsNullOrWhiteSpace(req.Body))
                return Results.BadRequest("Body is required.");

            var success = await emailService.SendEmailAsync(req.ToEmail, req.Subject, req.Body);
            return success
                ? Results.Ok("Test email sent successfully!")
                : Results.BadRequest("Failed to send test email. Check server logs for details.");
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Failed to send test email: {ex.Message}");
        }
    });
}

app.Run();
