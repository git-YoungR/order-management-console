using System.Text.Json;

namespace RepairOrderManagementConsole.Common;

public static class HttpResponseExtension
{
    public static async Task PrintAbpErrorAsync(this HttpResponseMessage response)
    {
        var errorContent = await response.Content.ReadAsStringAsync();

        try
        {
            using var doc = JsonDocument.Parse(errorContent);
            var message = doc.RootElement.GetProperty("error").GetProperty("message").GetString();
            Console.WriteLine($"Server error: {message}");
        }
        catch
        {
            Console.WriteLine($"Unexpected server response: {errorContent}");
        }
    }
}