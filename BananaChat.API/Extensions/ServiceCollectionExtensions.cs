using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Authentication.Auth;
using BananaChat.API.Services.Authentication.Email;
using BananaChat.API.Services.Authentication.Otp;
using BananaChat.API.Services.Authentication.Password;
using BananaChat.API.Services.Configuration;
using BananaChat.API.Services.Encryption;
using BananaChat.API.Services.Friends;
using BananaChat.API.Services.Users;
using BananaChat.API.Services.Messages;
using BananaChat.API.Validators;
using FluentValidation;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;

namespace BananaChat.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Add Entity Framework
        services.AddDbContext<BananaChatDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Add Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFriendRepository, FriendRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();

        // Add Encryption Services
        services.AddSingleton<IEncryptionService, EncryptionService>();
        services.AddScoped<ISecureConfigurationService, SecureConfigurationService>();

        // Add Services
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IFriendService, FriendService>();
        services.AddScoped<IMessageService, MessageService>();

        // Register SmtpClient and factory
        services.AddTransient<ISmtpClient, SmtpClient>();
        services.AddSingleton<Func<ISmtpClient>>(provider => provider.GetRequiredService<ISmtpClient>);

        services.AddScoped<IEmailService, EmailService>();

        // Add FluentValidation
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

        return services;
    }
}