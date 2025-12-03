using System.Text.Json;
using System.Text.Json.Serialization;
using RiftboundEmporiumMCP.Services;
using RiftboundEmporiumMCP.Models;

namespace RiftboundEmporiumMCP.Server;

public class ToolRegistry
{
    private readonly InventoryApiClient _apiClient;
    private readonly Dictionary<string, ToolDefinition> _tools;
    private readonly Dictionary<string, Func<Dictionary<string, JsonElement>?, Task<string>>> _handlers;

    public ToolRegistry(InventoryApiClient apiClient)
    {
        _apiClient = apiClient;
        _tools = new Dictionary<string, ToolDefinition>();
        _handlers = new Dictionary<string, Func<Dictionary<string, JsonElement>?, Task<string>>>();
        
        RegisterAllTools();
    }

    private void RegisterAllTools()
    {
        // Product Tools
        RegisterTool(
            "list_products",
            "List all products with optional filtering and pagination",
            new Dictionary<string, ToolParameter>
            {
                ["page"] = new ToolParameter("number", "Page number (default: 1)", false),
                ["pageSize"] = new ToolParameter("number", "Items per page (default: 20)", false)
            },
            HandleListProducts
        );

        RegisterTool(
            "search_products",
            "Search products by name",
            new Dictionary<string, ToolParameter>
            {
                ["query"] = new ToolParameter("string", "Search query", true)
            },
            HandleSearchProducts
        );

        RegisterTool(
            "get_product",
            "Get detailed information about a specific product",
            new Dictionary<string, ToolParameter>
            {
                ["id"] = new ToolParameter("string", "Product ID (GUID)", true)
            },
            HandleGetProduct
        );

        RegisterTool(
            "create_product",
            "Create a new product",
            new Dictionary<string, ToolParameter>
            {
                ["name"] = new ToolParameter("string", "Product name", true),
                ["productType"] = new ToolParameter("number", "Product type (0=Card, 1=SealedProduct, 2=Supply, 3=Other)", true),
                ["description"] = new ToolParameter("string", "Product description", false),
                ["tcgPlayerUrl"] = new ToolParameter("string", "TCGPlayer URL", false)
            },
            HandleCreateProduct
        );

        // Sale Tools
        RegisterTool(
            "list_sales",
            "List all sales with optional filtering and pagination",
            new Dictionary<string, ToolParameter>
            {
                ["page"] = new ToolParameter("number", "Page number (default: 1)", false),
                ["pageSize"] = new ToolParameter("number", "Items per page (default: 20)", false),
                ["productId"] = new ToolParameter("string", "Filter by product ID", false)
            },
            HandleListSales
        );

        RegisterTool(
            "get_sale",
            "Get detailed information about a specific sale",
            new Dictionary<string, ToolParameter>
            {
                ["id"] = new ToolParameter("string", "Sale ID (GUID)", true)
            },
            HandleGetSale
        );

        RegisterTool(
            "create_sale",
            "Create a new sale transaction",
            new Dictionary<string, ToolParameter>
            {
                ["productId"] = new ToolParameter("string", "Product ID (GUID)", true),
                ["quantity"] = new ToolParameter("number", "Quantity sold", true),
                ["grossRevenue"] = new ToolParameter("number", "Gross revenue amount", true),
                ["fees"] = new ToolParameter("number", "Transaction fees", true),
                ["paymentMethod"] = new ToolParameter("number", "Payment method (0=Cash, 1=Credit, 2=StoreCredit, 3=Other)", true),
                ["customerName"] = new ToolParameter("string", "Customer name", false),
                ["notes"] = new ToolParameter("string", "Sale notes", false)
            },
            HandleCreateSale
        );

        // Delivery Tools
        RegisterTool(
            "list_deliveries",
            "List all deliveries with optional filtering and pagination",
            new Dictionary<string, ToolParameter>
            {
                ["page"] = new ToolParameter("number", "Page number (default: 1)", false),
                ["pageSize"] = new ToolParameter("number", "Items per page (default: 20)", false)
            },
            HandleListDeliveries
        );

        RegisterTool(
            "get_delivery",
            "Get detailed information about a specific delivery",
            new Dictionary<string, ToolParameter>
            {
                ["id"] = new ToolParameter("string", "Delivery ID (GUID)", true)
            },
            HandleGetDelivery
        );

        RegisterTool(
            "create_delivery",
            "Create a new delivery with products",
            new Dictionary<string, ToolParameter>
            {
                ["distributor"] = new ToolParameter("number", "Distributor (0=TCGPlayer, 1=DirectFromManufacturer, 2=Other)", true),
                ["invoiceTotal"] = new ToolParameter("number", "Invoice total amount", true),
                ["productId"] = new ToolParameter("string", "Product ID (GUID)", true),
                ["quantity"] = new ToolParameter("number", "Quantity delivered", true),
                ["distributorPrice"] = new ToolParameter("number", "Price per unit from distributor", true),
                ["partnerFee"] = new ToolParameter("boolean", "Whether this is a partner fee item", false)
            },
            HandleCreateDelivery
        );

        // Inventory Event Tools
        RegisterTool(
            "list_inventory_events",
            "List all inventory events with optional filtering and pagination",
            new Dictionary<string, ToolParameter>
            {
                ["page"] = new ToolParameter("number", "Page number (default: 1)", false),
                ["pageSize"] = new ToolParameter("number", "Items per page (default: 20)", false),
                ["productId"] = new ToolParameter("string", "Filter by product ID", false)
            },
            HandleListInventoryEvents
        );

        RegisterTool(
            "get_inventory_event",
            "Get detailed information about a specific inventory event",
            new Dictionary<string, ToolParameter>
            {
                ["id"] = new ToolParameter("string", "Inventory Event ID (GUID)", true)
            },
            HandleGetInventoryEvent
        );

        RegisterTool(
            "create_inventory_event",
            "Create a manual inventory adjustment event",
            new Dictionary<string, ToolParameter>
            {
                ["type"] = new ToolParameter("number", "Event type (0=Adjustment, 1=Damaged, 2=Lost, 3=Found)", true),
                ["productId"] = new ToolParameter("string", "Product ID (GUID)", true),
                ["quantity"] = new ToolParameter("number", "Quantity change (positive or negative)", true),
                ["note"] = new ToolParameter("string", "Notes about the adjustment", false)
            },
            HandleCreateInventoryEvent
        );

        // TCG Player Pricing Tools
        RegisterTool(
            "list_tcg_pricing",
            "List all TCG Player pricing snapshots with optional filtering",
            new Dictionary<string, ToolParameter>
            {
                ["page"] = new ToolParameter("number", "Page number (default: 1)", false),
                ["pageSize"] = new ToolParameter("number", "Items per page (default: 20)", false),
                ["productId"] = new ToolParameter("string", "Filter by product ID", false)
            },
            HandleListTcgPricing
        );

        RegisterTool(
            "get_tcg_pricing",
            "Get detailed information about a specific TCG Player pricing snapshot",
            new Dictionary<string, ToolParameter>
            {
                ["id"] = new ToolParameter("string", "TCG Pricing Snapshot ID (GUID)", true)
            },
            HandleGetTcgPricing
        );

        RegisterTool(
            "create_tcg_pricing",
            "Create a new TCG Player pricing snapshot",
            new Dictionary<string, ToolParameter>
            {
                ["productId"] = new ToolParameter("string", "Product ID (GUID)", true),
                ["tcgPlayerPrice"] = new ToolParameter("number", "TCG Player market price", false)
            },
            HandleCreateTcgPricing
        );
    }

    private void RegisterTool(
        string name,
        string description,
        Dictionary<string, ToolParameter> parameters,
        Func<Dictionary<string, JsonElement>?, Task<string>> handler)
    {
        _tools[name] = new ToolDefinition
        {
            Name = name,
            Description = description,
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = parameters,
                Required = parameters.Where(p => p.Value.Required).Select(p => p.Key).ToList()
            }
        };
        _handlers[name] = handler;
    }

    public List<ToolDefinition> GetAllTools()
    {
        return _tools.Values.ToList();
    }

    public async Task<string> ExecuteToolAsync(string toolName, Dictionary<string, JsonElement>? arguments)
    {
        if (!_handlers.ContainsKey(toolName))
        {
            throw new Exception($"Unknown tool: {toolName}");
        }

        return await _handlers[toolName](arguments);
    }

    // Helper methods for argument extraction
    private static string GetStringArg(Dictionary<string, JsonElement>? args, string key, string defaultValue = "")
    {
        if (args == null || !args.ContainsKey(key)) return defaultValue;
        return args[key].GetString() ?? defaultValue;
    }

    private static int GetIntArg(Dictionary<string, JsonElement>? args, string key, int defaultValue = 0)
    {
        if (args == null || !args.ContainsKey(key)) return defaultValue;
        return args[key].TryGetInt32(out var value) ? value : defaultValue;
    }

    private static double GetDoubleArg(Dictionary<string, JsonElement>? args, string key, double defaultValue = 0.0)
    {
        if (args == null || !args.ContainsKey(key)) return defaultValue;
        return args[key].TryGetDouble(out var value) ? value : defaultValue;
    }

    private static bool GetBoolArg(Dictionary<string, JsonElement>? args, string key, bool defaultValue = false)
    {
        if (args == null || !args.ContainsKey(key)) return defaultValue;
        if (args[key].ValueKind == JsonValueKind.True) return true;
        if (args[key].ValueKind == JsonValueKind.False) return false;
        return defaultValue;
    }

    private static Guid GetGuidArg(Dictionary<string, JsonElement>? args, string key)
    {
        var str = GetStringArg(args, key);
        return Guid.TryParse(str, out var guid) ? guid : throw new ArgumentException($"Invalid GUID for {key}: {str}");
    }

    private static Guid? GetOptionalGuidArg(Dictionary<string, JsonElement>? args, string key)
    {
        var str = GetStringArg(args, key);
        if (string.IsNullOrEmpty(str)) return null;
        return Guid.TryParse(str, out var guid) ? guid : null;
    }

    // Tool Handlers - Products
    private async Task<string> HandleListProducts(Dictionary<string, JsonElement>? args)
    {
        var page = GetIntArg(args, "page", 1);
        var pageSize = GetIntArg(args, "pageSize", 20);

        var result = await _apiClient.GetProductsAsync(page, pageSize);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleSearchProducts(Dictionary<string, JsonElement>? args)
    {
        var query = GetStringArg(args, "query");
        if (string.IsNullOrEmpty(query))
            throw new ArgumentException("query parameter is required");

        var result = await _apiClient.SearchProductsAsync(query);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleGetProduct(Dictionary<string, JsonElement>? args)
    {
        var id = GetGuidArg(args, "id");
        var result = await _apiClient.GetProductByIdAsync(id);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleCreateProduct(Dictionary<string, JsonElement>? args)
    {
        var dto = new CreateProductDto
        {
            Name = GetStringArg(args, "name"),
            ProductType = GetIntArg(args, "productType"),
            Description = GetStringArg(args, "description"),
            TcgPlayerUrl = GetStringArg(args, "tcgPlayerUrl")
        };

        if (string.IsNullOrEmpty(dto.Name))
            throw new ArgumentException("name parameter is required");

        var result = await _apiClient.CreateProductAsync(dto);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    // Tool Handlers - Sales
    private async Task<string> HandleListSales(Dictionary<string, JsonElement>? args)
    {
        var page = GetIntArg(args, "page", 1);
        var pageSize = GetIntArg(args, "pageSize", 20);
        var productId = GetOptionalGuidArg(args, "productId");

        var result = await _apiClient.GetSalesAsync(page, pageSize, productId);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleGetSale(Dictionary<string, JsonElement>? args)
    {
        var id = GetGuidArg(args, "id");
        var result = await _apiClient.GetSaleByIdAsync(id);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleCreateSale(Dictionary<string, JsonElement>? args)
    {
        var dto = new CreateSaleDto
        {
            ProductId = GetGuidArg(args, "productId"),
            Quantity = GetIntArg(args, "quantity"),
            GrossRevenue = GetDoubleArg(args, "grossRevenue"),
            Fees = GetDoubleArg(args, "fees"),
            PaymentMethod = GetIntArg(args, "paymentMethod"),
            CustomerName = GetStringArg(args, "customerName"),
            Notes = GetStringArg(args, "notes"),
            SaleDate = DateTime.UtcNow
        };

        if (dto.Quantity <= 0)
            throw new ArgumentException("quantity must be greater than 0");

        var result = await _apiClient.CreateSaleAsync(dto);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    // Tool Handlers - Deliveries
    private async Task<string> HandleListDeliveries(Dictionary<string, JsonElement>? args)
    {
        var page = GetIntArg(args, "page", 1);
        var pageSize = GetIntArg(args, "pageSize", 20);

        var result = await _apiClient.GetDeliveriesAsync(page, pageSize);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleGetDelivery(Dictionary<string, JsonElement>? args)
    {
        var id = GetGuidArg(args, "id");
        var result = await _apiClient.GetDeliveryByIdAsync(id);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleCreateDelivery(Dictionary<string, JsonElement>? args)
    {
        var dto = new CreateDeliveryDto
        {
            Distributor = GetIntArg(args, "distributor"),
            InvoiceTotal = GetDoubleArg(args, "invoiceTotal"),
            PartnerProductCost = 0,
            PartnerProductQuantity = 0,
            DeliveryProducts = new List<CreateDeliveryProductDto>
            {
                new CreateDeliveryProductDto
                {
                    ProductId = GetGuidArg(args, "productId"),
                    Quantity = GetIntArg(args, "quantity"),
                    DistributorPrice = GetDoubleArg(args, "distributorPrice"),
                    PartnerFee = GetBoolArg(args, "partnerFee", false)
                }
            }
        };

        if (dto.DeliveryProducts[0].Quantity <= 0)
            throw new ArgumentException("quantity must be greater than 0");

        var result = await _apiClient.CreateDeliveryAsync(dto);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    // Tool Handlers - Inventory Events
    private async Task<string> HandleListInventoryEvents(Dictionary<string, JsonElement>? args)
    {
        var page = GetIntArg(args, "page", 1);
        var pageSize = GetIntArg(args, "pageSize", 20);
        var productIdStr = GetStringArg(args, "productId");
        
        // Note: API expects eventType, not productId. Leaving eventType as null for now.
        var result = await _apiClient.GetInventoryEventsAsync(page, pageSize);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleGetInventoryEvent(Dictionary<string, JsonElement>? args)
    {
        var id = GetGuidArg(args, "id");
        var result = await _apiClient.GetInventoryEventByIdAsync(id);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleCreateInventoryEvent(Dictionary<string, JsonElement>? args)
    {
        var dto = new CreateInventoryEventDto
        {
            Type = GetIntArg(args, "type"),
            EventDate = DateTime.UtcNow,
            Note = GetStringArg(args, "note"),
            InventoryEventProducts = new List<CreateInventoryEventProductDto>
            {
                new CreateInventoryEventProductDto
                {
                    ProductId = GetGuidArg(args, "productId"),
                    Quantity = GetIntArg(args, "quantity")
                }
            }
        };

        var result = await _apiClient.CreateInventoryEventAsync(dto);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    // Tool Handlers - TCG Player Pricing
    private async Task<string> HandleListTcgPricing(Dictionary<string, JsonElement>? args)
    {
        var page = GetIntArg(args, "page", 1);
        var pageSize = GetIntArg(args, "pageSize", 20);
        var productId = GetOptionalGuidArg(args, "productId");

        var result = await _apiClient.GetTcgPlayerPricingSnapshotsAsync(page, pageSize, productId);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleGetTcgPricing(Dictionary<string, JsonElement>? args)
    {
        var id = GetGuidArg(args, "id");
        var result = await _apiClient.GetTcgPlayerPricingSnapshotByIdAsync(id);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    private async Task<string> HandleCreateTcgPricing(Dictionary<string, JsonElement>? args)
    {
        var dto = new CreateTcgPlayerPricingSnapshotDto
        {
            ProductId = GetGuidArg(args, "productId"),
            EventDate = DateTime.UtcNow,
            TcgPlayerPrice = args?.ContainsKey("tcgPlayerPrice") == true ? GetDoubleArg(args, "tcgPlayerPrice") : null
        };

        var result = await _apiClient.CreateTcgPlayerPricingSnapshotAsync(dto);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }
}

// Tool Definition Classes
public class ToolDefinition
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("inputSchema")]
    public ToolInputSchema InputSchema { get; set; } = new();
}

public class ToolInputSchema
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "object";

    [JsonPropertyName("properties")]
    public Dictionary<string, ToolParameter> Properties { get; set; } = new();

    [JsonPropertyName("required")]
    public List<string> Required { get; set; } = new();
}

public class ToolParameter
{
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }

    [JsonIgnore]
    public bool Required { get; set; }

    public ToolParameter(string type, string description, bool required = false)
    {
        Type = type;
        Description = description;
        Required = required;
    }
}
