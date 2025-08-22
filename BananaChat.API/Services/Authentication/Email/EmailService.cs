using BananaChat.API.Services.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;

namespace BananaChat.API.Services.Authentication.Email;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;
    private readonly ISecureConfigurationService _secureConfig;
    private readonly Func<ISmtpClient> _smtpClientFactory;
    private readonly EmailSettings _emailSettings;

    public EmailService(
        IConfiguration configuration,
        ILogger<EmailService> logger,
        ISecureConfigurationService secureConfig,
        Func<ISmtpClient> smtpClientFactory)
    {
        _configuration = configuration;
        _logger = logger;
        _secureConfig = secureConfig;
        _smtpClientFactory = smtpClientFactory;
        _emailSettings = new EmailSettings();
        _configuration.GetSection("EmailSettings").Bind(_emailSettings);
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = false)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_emailSettings.FromEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(isHtml ? TextFormat.Html : TextFormat.Plain) { Text = body };

            using var smtp = _smtpClientFactory();

            // Automatically determine the best security option based on the port
            var options = _emailSettings.SmtpPort switch
            {
                465 => SecureSocketOptions.SslOnConnect,
                587 => SecureSocketOptions.StartTls,
                _ => SecureSocketOptions.Auto
            };

            await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, options);

            if (!string.IsNullOrEmpty(_emailSettings.Username))
            {
                var password = _secureConfig.GetEmailPassword();
                await smtp.AuthenticateAsync(_emailSettings.Username, password);
            }

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            _logger.LogInformation("Email sent successfully to {To} with subject: {Subject}", to, subject);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To} with subject: {Subject}", to, subject);
            return false;
        }
    }

    public async Task<bool> SendOtpEmailAsync(string to, string username, string otp)
    {
        var subject = "Your BananaChat OTP Code";
        var body = GenerateOtpEmailBody(username, otp);

        return await SendEmailAsync(to, subject, body, true);
    }

    public async Task<bool> SendWelcomeEmailAsync(string to, string username)
    {
        var subject = "Welcome to BananaChat!";
        var body = GenerateWelcomeEmailBody(username);

        return await SendEmailAsync(to, subject, body, true);
    }

    public async Task<bool> SendPasswordResetEmailAsync(string to, string username, string resetToken)
    {
        var subject = "Password Reset Request - BananaChat";
        var body = GeneratePasswordResetEmailBody(username, resetToken);

        return await SendEmailAsync(to, subject, body, true);
    }

    public async Task<bool> SendPasswordResetOtpEmailAsync(string to, string username, string otp)
    {
        var subject = "Password Reset OTP - BananaChat";
        var body = GeneratePasswordResetOtpEmailBody(username, otp);

        return await SendEmailAsync(to, subject, body, true);
    }

    private string GenerateOtpEmailBody(string username, string otp)
    {
        return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8'>
                <title>Your OTP Code</title>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #FFD700; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
                    .content {{ background-color: #f9f9f9; padding: 20px; border-radius: 0 0 5px 5px; }}
                    .otp-code {{ font-size: 32px; font-weight: bold; text-align: center; color: #FFD700; background-color: #333; padding: 15px; margin: 20px 0; border-radius: 5px; letter-spacing: 5px; }}
                    .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>🍌 BananaChat</h1>
                    </div>
                    <div class='content'>
                        <h2>Hello {username}!</h2>
                        <p>You have requested to log in to your BananaChat account. Please use the following OTP code to complete your login:</p>
                        
                        <div class='otp-code'>{otp}</div>
                        
                        <p><strong>Important:</strong></p>
                        <ul>
                            <li>This code will expire in 5 minutes</li>
                            <li>Do not share this code with anyone</li>
                            <li>If you didn't request this code, please ignore this email</li>
                        </ul>
                        
                        <p>Best regards,<br>The BananaChat Team</p>
                    </div>
                    <div class='footer'>
                        <p>This is an automated message. Please do not reply to this email.</p>
                    </div>
                </div>
            </body>
            </html>";
    }

    private string GenerateWelcomeEmailBody(string username)
    {
        return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8'>
                <title>Welcome to BananaChat!</title>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #FFD700; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
                    .content {{ background-color: #f9f9f9; padding: 20px; border-radius: 0 0 5px 5px; }}
                    .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>🍌 Welcome to BananaChat!</h1>
                    </div>
                    <div class='content'>
                        <h2>Hello {username}!</h2>
                        <p>Welcome to BananaChat! Your account has been successfully created.</p>
                        
                        <p>You can now:</p>
                        <ul>
                            <li>Log in to your account</li>
                            <li>Add friends and start chatting</li>
                            <li>Enjoy secure, real-time messaging</li>
                        </ul>
                        
                        <p>Thank you for choosing BananaChat!</p>
                        
                        <p>Best regards,<br>The BananaChat Team</p>
                    </div>
                    <div class='footer'>
                        <p>This is an automated message. Please do not reply to this email.</p>
                    </div>
                </div>
            </body>
            </html>";
    }

    private string GeneratePasswordResetEmailBody(string username, string resetToken)
    {
        return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8'>
                <title>Password Reset Request</title>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #FFD700; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
                    .content {{ background-color: #f9f9f9; padding: 20px; border-radius: 0 0 5px 5px; }}
                    .reset-token {{ font-size: 24px; font-weight: bold; text-align: center; color: #FFD700; background-color: #333; padding: 15px; margin: 20px 0; border-radius: 5px; letter-spacing: 3px; }}
                    .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>🍌 BananaChat</h1>
                    </div>
                    <div class='content'>
                        <h2>Hello {username}!</h2>
                        <p>You have requested to reset your password. Please use the following token to complete your password reset:</p>
                        
                        <div class='reset-token'>{resetToken}</div>
                        
                        <p><strong>Important:</strong></p>
                        <ul>
                            <li>This token will expire in 1 hour</li>
                            <li>Do not share this token with anyone</li>
                            <li>If you didn't request this reset, please ignore this email</li>
                        </ul>
                        
                        <p>Best regards,<br>The BananaChat Team</p>
                    </div>
                    <div class='footer'>
                        <p>This is an automated message. Please do not reply to this email.</p>
                    </div>
                </div>
            </body>
            </html>";
    }

    private string GeneratePasswordResetOtpEmailBody(string username, string otp)
    {
        return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8'>
                <title>Password Reset OTP - BananaChat</title>
                <style>
                    body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background-color: #FFD700; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
                    .content {{ background-color: #f9f9f9; padding: 20px; border-radius: 0 0 5px 5px; }}
                    .otp-code {{ font-size: 32px; font-weight: bold; text-align: center; color: #FFD700; background-color: #333; padding: 15px; margin: 20px 0; border-radius: 5px; letter-spacing: 5px; }}
                    .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #666; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>🍌 BananaChat</h1>
                    </div>
                    <div class='content'>
                        <h2>Hello {username}!</h2>
                        <p>You have requested to reset your password. Please use the following OTP code to complete your password reset:</p>
                        
                        <div class='otp-code'>{otp}</div>
                        
                        <p><strong>Important:</strong></p>
                        <ul>
                            <li>This code will expire in 5 minutes</li>
                            <li>Do not share this code with anyone</li>
                            <li>If you didn't request this reset, please ignore this email</li>
                        </ul>
                        
                        <p>Best regards,<br>The BananaChat Team</p>
                    </div>
                    <div class='footer'>
                        <p>This is an automated message. Please do not reply to this email.</p>
                    </div>
                </div>
            </body>
            </html>";
    }
}

public class EmailSettings
{
    public string SmtpServer { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = true;
}