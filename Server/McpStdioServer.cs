using System.Text.Json;
using System.Text.Json.Serialization;
using RiftboundEmporiumMCP.Server.Protocol;
using RiftboundEmporiumMCP.Services;

namespace RiftboundEmporiumMCP.Server;

public class McpStdioServer
{
    private readonly InventoryApiClient _apiClient;
    private readonly ToolRegistry _toolRegistry;
    private readonly JsonSerializerOptions _jsonOptions;
    private bool _initialized = false;

    public McpStdioServer(InventoryApiClient apiClient)
    {
        _apiClient = apiClient;
        _toolRegistry = new ToolRegistry(apiClient);
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false
        };
    }

    public async Task RunAsync()
    {
        // Write server info to stderr for debugging
        await Console.Error.WriteLineAsync("RiftboundEmporiumMCP server starting...");
        
        using var stdin = Console.OpenStandardInput();
        using var stdout = Console.OpenStandardOutput();
        using var reader = new StreamReader(stdin);
        using var writer = new StreamWriter(stdout) { AutoFlush = true };

        await Console.Error.WriteLineAsync("Server ready, waiting for messages...");

        while (true)
        {
            try
            {
                var line = await reader.ReadLineAsync();
                if (line == null)
                {
                    await Console.Error.WriteLineAsync("stdin closed, shutting down");
                    break;
                }

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                await Console.Error.WriteLineAsync($"Received: {line}");

                var response = await HandleMessageAsync(line);
                if (response != null)
                {
                    var responseJson = JsonSerializer.Serialize(response, _jsonOptions);
                    await writer.WriteLineAsync(responseJson);
                    await Console.Error.WriteLineAsync($"Sent: {responseJson}");
                }
            }
            catch (Exception ex)
            {
                await Console.Error.WriteLineAsync($"Error processing message: {ex.Message}");
                await Console.Error.WriteLineAsync(ex.StackTrace);
            }
        }
    }

    private async Task<JsonRpcResponse?> HandleMessageAsync(string messageJson)
    {
        try
        {
            var request = JsonSerializer.Deserialize<JsonRpcRequest>(messageJson, _jsonOptions);
            if (request == null)
            {
                return CreateErrorResponse(null, -32700, "Parse error");
            }

            return request.Method switch
            {
                "initialize" => await HandleInitializeAsync(request),
                "tools/list" => HandleToolsList(request),
                "tools/call" => await HandleToolCallAsync(request),
                "notifications/initialized" => null, // Notification, no response
                _ => CreateErrorResponse(request.Id, -32601, $"Method not found: {request.Method}")
            };
        }
        catch (JsonException ex)
        {
            await Console.Error.WriteLineAsync($"JSON parse error: {ex.Message}");
            return CreateErrorResponse(null, -32700, "Parse error");
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Unexpected error: {ex.Message}");
            return CreateErrorResponse(null, -32603, "Internal error");
        }
    }

    private Task<JsonRpcResponse> HandleInitializeAsync(JsonRpcRequest request)
    {
        _initialized = true;

        var result = new
        {
            protocolVersion = "2024-11-05",
            capabilities = new
            {
                tools = new { }
            },
            serverInfo = new
            {
                name = "riftbound-emporium-mcp",
                version = "1.0.0"
            }
        };

        return Task.FromResult(new JsonRpcResponse
        {
            Jsonrpc = "2.0",
            Id = request.Id,
            Result = JsonSerializer.SerializeToElement(result, _jsonOptions)
        });
    }

    private JsonRpcResponse HandleToolsList(JsonRpcRequest request)
    {
        if (!_initialized)
        {
            return CreateErrorResponse(request.Id, -32002, "Server not initialized");
        }

        var tools = _toolRegistry.GetAllTools();
        var result = new { tools };

        return new JsonRpcResponse
        {
            Jsonrpc = "2.0",
            Id = request.Id,
            Result = JsonSerializer.SerializeToElement(result, _jsonOptions)
        };
    }

    private async Task<JsonRpcResponse> HandleToolCallAsync(JsonRpcRequest request)
    {
        if (!_initialized)
        {
            return CreateErrorResponse(request.Id, -32002, "Server not initialized");
        }

        try
        {
            var paramsElement = request.Params;
            if (paramsElement == null)
            {
                return CreateErrorResponse(request.Id, -32602, "Invalid params");
            }

            var toolCallParams = JsonSerializer.Deserialize<ToolCallParams>(paramsElement.Value, _jsonOptions);
            if (toolCallParams == null || string.IsNullOrEmpty(toolCallParams.Name))
            {
                return CreateErrorResponse(request.Id, -32602, "Invalid params: missing tool name");
            }

            var toolResult = await _toolRegistry.ExecuteToolAsync(toolCallParams.Name, toolCallParams.Arguments);

            var result = new
            {
                content = new[]
                {
                    new
                    {
                        type = "text",
                        text = toolResult
                    }
                }
            };

            return new JsonRpcResponse
            {
                Jsonrpc = "2.0",
                Id = request.Id,
                Result = JsonSerializer.SerializeToElement(result, _jsonOptions)
            };
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Tool execution error: {ex.Message}");
            return CreateErrorResponse(request.Id, -32000, $"Tool execution failed: {ex.Message}");
        }
    }

    private JsonRpcResponse CreateErrorResponse(JsonElement? id, int code, string message)
    {
        return new JsonRpcResponse
        {
            Jsonrpc = "2.0",
            Id = id,
            Error = new JsonRpcError
            {
                Code = code,
                Message = message
            }
        };
    }
}
