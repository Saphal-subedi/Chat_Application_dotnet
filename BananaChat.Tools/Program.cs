using BananaChat.Tools.Tools;

namespace BananaChat.Tools;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== 🍌 BananaChat Tools ===\n");
        Console.WriteLine("Choose an option:");
        Console.WriteLine("  1. Generate AES encryption key and IV");
        Console.WriteLine("  2. Encrypt a value using AES");
        Console.WriteLine("  3. Generate a secure JWT secret");
        Console.Write("Enter your choice (1-3): ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                EncryptionTool.GenerateEncryptionKey();
                break;
            case "2":
                Console.Write("Enter the value to encrypt: ");
                var value = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("No value entered. Aborting.");
                    return;
                }
                EncryptionTool.EncryptValue(value);
                break;
            case "3":
                JwtTool.GenerateJwtSecret();
                break;
            default:
                Console.WriteLine("Invalid choice. Exiting.");
                break;
        }
    }
}