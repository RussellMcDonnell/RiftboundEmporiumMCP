using System.Text.Json;
using RiftboundEmporiumMCP.Server;
using RiftboundEmporiumMCP.Services;

namespace RiftboundEmporiumMCP;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Get API base URL from environment variable or use default
            var apiBaseUrl = Environment.GetEnvironmentVariable("INVENTORY_API_URL") ?? "http://localhost:5000";
            
            // Initialize the API client
            var apiClient = new InventoryApiClient(apiBaseUrl);

            // Create and run the MCP server
            var server = new McpStdioServer(apiClient);
            await server.RunAsync();
        }
        catch (Exception ex)
        {
            // Write error to stderr
            await Console.Error.WriteLineAsync($"Fatal error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
