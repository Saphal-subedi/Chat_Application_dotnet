using BananaChatClient.Console.Services;
using BananaChatClient.Console.UI;

namespace BananaChatClient.Console;

class Program
{
    static async Task Main(string[] args)
    {
        var chatClient = new ChatClient();
        var consoleUI = new ConsoleUI(chatClient);

        try
        {
            await consoleUI.RunAsync();
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"An error occurred: {ex.Message}");
        }
        finally
        {
            await chatClient.DisconnectAsync();
        }
    }
}
