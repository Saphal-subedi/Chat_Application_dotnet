using BananaChat.API.Services.Authentication.Email;
using BananaChat.API.Services.Configuration;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace BananaChat.Test.Services.Authentications.Email
{
    public class EmailServiceTests
    {
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<ILogger<EmailService>> _mockLogger;
        private readonly Mock<ISecureConfigurationService> _mockSecureConfig;
        private readonly Mock<ISmtpClient> _mockSmtpClient;
        private readonly Func<ISmtpClient> _smtpClientFactory;
        private readonly EmailService _emailService;

        public EmailServiceTests()
        {
            _mockConfiguration = new Mock<IConfiguration>();
            _mockLogger = new Mock<ILogger<EmailService>>();
            _mockSecureConfig = new Mock<ISecureConfigurationService>();
            _mockSmtpClient = new Mock<ISmtpClient>();

            _smtpClientFactory = () => _mockSmtpClient.Object;

            var emailSettings = new Dictionary<string, string>
            {
                {"EmailSettings:SmtpServer", "smtp.test.com"},
                {"EmailSettings:SmtpPort", "587"},
                {"EmailSettings:Username", "testuser"},
                {"EmailSettings:FromEmail", "from@test.com"},
                {"EmailSettings:FromName", "BananaChat Test"},
                {"EmailSettings:UseSsl", "true"}
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(emailSettings!)
                .Build();

            _mockConfiguration.Setup(c => c.GetSection(It.Is<string>(s => s == "EmailSettings")))
                .Returns(configuration.GetSection("EmailSettings"));

            _mockSecureConfig.Setup(s => s.GetEmailPassword()).Returns("password");

            _emailService = new EmailService(
                _mockConfiguration.Object,
                _mockLogger.Object,
                _mockSecureConfig.Object,
                _smtpClientFactory
            );
        }

        [Fact]
        public async Task SendEmailAsync_WithValidInputs_ShouldSendEmail()
        {
            // Arrange
            var to = "recipient@test.com";
            var subject = "Test Email";
            var body = "This is a test.";

            // Act
            var result = await _emailService.SendEmailAsync(to, subject, body);

            // Assert
            Assert.True(result);
            _mockSmtpClient.Verify(s => s.ConnectAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<MailKit.Security.SecureSocketOptions>(), It.IsAny<CancellationToken>()), Times.Once);
            _mockSmtpClient.Verify(s => s.AuthenticateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
            _mockSmtpClient.Verify(s => s.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>(), null), Times.Once);
            _mockSmtpClient.Verify(s => s.DisconnectAsync(true, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SendOtpEmailAsync_ShouldCallSendEmailAsyncWithCorrectParameters()
        {
            // Arrange
            var to = "user@test.com";
            var username = "testuser";
            var otp = "123456";

            // Act
            await _emailService.SendOtpEmailAsync(to, username, otp);

            // Assert
            _mockSmtpClient.Verify(s => s.SendAsync(It.Is<MimeMessage>(m =>
               m.Subject == "Your BananaChat OTP Code" &&
               m.HtmlBody.Contains(otp)
           ), It.IsAny<CancellationToken>(), null), Times.Once);
        }

        [Fact]
        public async Task SendEmailAsync_WhenSmtpClientThrows_ShouldReturnFalseAndLogEror()
        {
            // Arrange
            var to = "recipient@test.com";
            var subject = "Test Email";
            var body = "This is a test.";

            _mockSmtpClient.Setup(s => s.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>(), null))
                .ThrowsAsync(new Exception("SMTP error"));

            // Act
            var result = await _emailService.SendEmailAsync(to, subject, body);

            // Assert
            Assert.False(result);
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to send email")),
                    It.IsAny<Exception>(),
                    It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
                Times.Once);
        }
    }
}
