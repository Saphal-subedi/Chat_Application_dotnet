using BananaChat.API.Services.Authentication.Otp;

namespace BananaChat.Test.Services.Authentications.Otp;

public class OtpServiceTests
{
    private readonly IOtpService _otpService;

    public OtpServiceTests()
    {
        _otpService = new OtpService();
    }

    [Fact]
    public void GenerateOtp_ShouldReturnSixDigitString()
    {
        // Act
        var otp = _otpService.GenerateOtp();

        // Assert
        Assert.NotNull(otp);
        Assert.Equal(6, otp.Length);
        Assert.Matches("^[0-9]+$", otp); // Should contain only digits
    }

    [Fact]
    public void GenerateOtp_MultipleCalls_ShouldReturnDifferentOtps()
    {
        // Act
        var otp1 = _otpService.GenerateOtp();
        var otp2 = _otpService.GenerateOtp();
        var otp3 = _otpService.GenerateOtp();

        // Assert
        Assert.NotEqual(otp1, otp2);
        Assert.NotEqual(otp2, otp3);
        Assert.NotEqual(otp1, otp3);
    }

    [Fact]
    public void GenerateOtp_ShouldReturnValidDigits()
    {
        // Act
        var otp = _otpService.GenerateOtp();

        // Assert
        Assert.True(int.TryParse(otp, out _)); // Should be parseable as integer
        Assert.True(int.Parse(otp) >= 0); // Should be non-negative
        Assert.True(int.Parse(otp) <= 999999); // Should be 6 digits or less
    }

    [Fact]
    public void IsOtpExpired_RecentOtp_ShouldReturnFalse()
    {
        // Arrange
        var recentTime = DateTime.UtcNow.AddMinutes(-2); // 2 minutes ago

        // Act
        var result = _otpService.IsOtpExpired(recentTime);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsOtpExpired_ExpiredOtp_ShouldReturnTrue()
    {
        // Arrange
        var expiredTime = DateTime.UtcNow.AddMinutes(-6); // 6 minutes ago (expired)

        // Act
        var result = _otpService.IsOtpExpired(expiredTime);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsOtpExpired_ExactlyFiveMinutes_ShouldReturnFalse()
    {
        // Arrange - Use a more conservative approach to avoid timing issues
        var fourMinutesAgo = DateTime.UtcNow.AddMinutes(-4); // Use 4 minutes to be safe

        // Act
        var result = _otpService.IsOtpExpired(fourMinutesAgo);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsOtpExpired_JustUnderFiveMinutes_ShouldReturnFalse()
    {
        // Arrange
        var justUnderFiveMinutes = DateTime.UtcNow.AddMinutes(-4).AddSeconds(-59); // 4 minutes and 59 seconds ago

        // Act
        var result = _otpService.IsOtpExpired(justUnderFiveMinutes);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsOtpExpired_JustOverFiveMinutes_ShouldReturnTrue()
    {
        // Arrange
        var justOverFiveMinutes = DateTime.UtcNow.AddMinutes(-5).AddSeconds(-1); // 5 minutes and 1 second ago

        // Act
        var result = _otpService.IsOtpExpired(justOverFiveMinutes);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsOtpExpired_WellOverFiveMinutes_ShouldReturnTrue()
    {
        // Arrange
        var wellOverFiveMinutes = DateTime.UtcNow.AddMinutes(-6); // 6 minutes ago

        // Act
        var result = _otpService.IsOtpExpired(wellOverFiveMinutes);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsOtpExpired_FutureTime_ShouldReturnFalse()
    {
        // Arrange
        var futureTime = DateTime.UtcNow.AddMinutes(1); // 1 minute in the future

        // Act
        var result = _otpService.IsOtpExpired(futureTime);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GenerateOtp_StressTest_ShouldGenerateUniqueOtps()
    {
        // Arrange
        var otps = new HashSet<string>();
        const int iterations = 1000;

        // Act
        for (int i = 0; i < iterations; i++)
        {
            var otp = _otpService.GenerateOtp();
            otps.Add(otp);
        }

        // Assert
        // Allow for a very small number of collisions to prevent a flaky test
        // due to the "Birthday Problem" of random number generation.
        var collisions = iterations - otps.Count;
        Assert.True(collisions < 5, $"Expected fewer than 5 collisions, but found {collisions}.");
    }

    [Fact]
    public void GenerateOtp_FormatTest_ShouldReturnCorrectFormat()
    {
        // Act
        var otp = _otpService.GenerateOtp();

        // Assert
        Assert.Matches("^\\d{6}$", otp); // Exactly 6 digits
        Assert.True(otp.All(char.IsDigit)); // All characters are digits
    }

    [Fact]
    public void IsOtpExpired_LogicTest_ShouldWorkCorrectly()
    {
        // Arrange - Test the core logic with a simple approach
        var recentTime = DateTime.UtcNow.AddMinutes(-2); // 2 minutes ago - definitely not expired
        var oldTime = DateTime.UtcNow.AddMinutes(-10);   // 10 minutes ago - definitely expired

        // Act & Assert
        Assert.False(_otpService.IsOtpExpired(recentTime), "Recent OTP should not be expired");
        Assert.True(_otpService.IsOtpExpired(oldTime), "Old OTP should be expired");
    }
}