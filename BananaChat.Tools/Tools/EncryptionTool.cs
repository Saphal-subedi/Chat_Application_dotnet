using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using BananaChat.Tools.Tools;

namespace BananaChat.Tools;

public static class EncryptionTool
{
    public static void EncryptValue(string value)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var encryptionService = new EncryptionService(configuration);
        var encryptedValue = encryptionService.Encrypt(value);

        Console.WriteLine("🔐 Encryption Result");
        Console.WriteLine("===================");
        Console.WriteLine($"Original value: {value}");
        Console.WriteLine($"Encrypted value: {encryptedValue}");
        Console.WriteLine();
        Console.WriteLine("📋 Copy the encrypted value above and paste it in your appsettings.json");
    }

    public static void DecryptValue(string encryptedValue)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var encryptionService = new EncryptionService(configuration);
        var decryptedValue = encryptionService.Decrypt(encryptedValue);

        Console.WriteLine("🔓 Decryption Result");
        Console.WriteLine("===================");
        Console.WriteLine($"Encrypted value: {encryptedValue}");
        Console.WriteLine($"Decrypted value: {decryptedValue}");
    }

    public static void GenerateEncryptionKey()
    {
        using (var aes = Aes.Create())
        {
            aes.GenerateKey();
            aes.GenerateIV();

            Console.WriteLine("🔑 Generated Encryption Keys");
            Console.WriteLine("============================");
            Console.WriteLine($"Key: {Convert.ToBase64String(aes.Key)}");
            Console.WriteLine($"IV: {Convert.ToBase64String(aes.IV)}");
            Console.WriteLine();
            Console.WriteLine("📋 Add these to your appsettings.json in the Encryption section:");
            Console.WriteLine("\"Encryption\": {");
            Console.WriteLine($"  \"Key\": \"{Convert.ToBase64String(aes.Key)}\",");
            Console.WriteLine($"  \"IV\": \"{Convert.ToBase64String(aes.IV)}\"");
            Console.WriteLine("}");
            Console.WriteLine();
            Console.WriteLine("⚠️  SECURITY WARNINGS:");
            Console.WriteLine("• Never commit these keys to source control");
            Console.WriteLine("• Store them securely (use user secrets in development)");
            Console.WriteLine("• Use different keys for different environments");
        }
    }
}