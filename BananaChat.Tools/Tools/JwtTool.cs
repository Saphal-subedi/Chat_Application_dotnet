using System.Security.Cryptography;

namespace BananaChat.Tools.Tools;

public static class JwtTool
{
    public static void GenerateJwtSecret()
    {
        Console.WriteLine("🔐 Generating Secure JWT Secret");
        Console.WriteLine("================================");
        Console.WriteLine();

        // Generate a cryptographically secure random string
        var jwtSecret = GenerateSecureSecret(64); // 64 characters for extra security

        Console.WriteLine("✅ JWT Secret Generated Successfully!");
        Console.WriteLine();
        Console.WriteLine("📋 Add this to your appsettings.json:");
        Console.WriteLine();
        Console.WriteLine("{");
        Console.WriteLine("  \"Jwt\": {");
        Console.WriteLine($"    \"Secret\": \"{jwtSecret}\",");
        Console.WriteLine("    \"Issuer\": \"BananaChat\",");
        Console.WriteLine("    \"Audience\": \"BananaChatUsers\",");
        Console.WriteLine("    \"ExpiryInMinutes\": 60");
        Console.WriteLine("  }");
        Console.WriteLine("}");
        Console.WriteLine();
        Console.WriteLine("⚠️  SECURITY WARNINGS:");
        Console.WriteLine("• Never commit this secret to source control");
        Console.WriteLine("• Store it securely (use user secrets in development)");
        Console.WriteLine("• Use different secrets for different environments");
        Console.WriteLine("• Rotate the secret periodically in production");
        Console.WriteLine();
        Console.WriteLine("💡 For development, you can use user secrets:");
        Console.WriteLine("   dotnet user-secrets set \"Jwt:Secret\" \"" + jwtSecret + "\"");
    }

    private static string GenerateSecureSecret(int length)
    {
        const string validChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()_+-=[]{}|;:,.<>?";
        
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[length];
        rng.GetBytes(bytes);
        
        var chars = new char[length];
        for (int i = 0; i < length; i++)
        {
            chars[i] = validChars[bytes[i] % validChars.Length];
        }
        
        return new string(chars);
    }
} 