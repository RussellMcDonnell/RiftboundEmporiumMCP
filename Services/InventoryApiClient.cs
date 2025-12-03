using System.Text;
using System.Text.Json;
using RiftboundEmporiumMCP.Models;

namespace RiftboundEmporiumMCP.Services;

public class InventoryApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public InventoryApiClient(string baseUrl = "http://localhost:5000")
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    // Delivery Methods
    public async Task<ApiResponse<PaginatedResult<DeliveryResponseDto>>> GetDeliveriesAsync(
        int page = 1, 
        int pageSize = 20, 
        int? distributor = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? sortBy = null,
        string? sortOrder = null)
    {
        var queryParams = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };
        
        if (distributor.HasValue) queryParams.Add($"distributor={distributor}");
        if (startDate.HasValue) queryParams.Add($"startDate={startDate:O}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate:O}");
        if (!string.IsNullOrEmpty(sortBy)) queryParams.Add($"sortBy={sortBy}");
        if (!string.IsNullOrEmpty(sortOrder)) queryParams.Add($"sortOrder={sortOrder}");

        var url = $"/api/v1/Deliveries?{string.Join("&", queryParams)}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<PaginatedResult<DeliveryResponseDto>>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<DeliveryResponseDto>> GetDeliveryByIdAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"/api/v1/Deliveries/{id}");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<DeliveryResponseDto>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<DeliveryResponseDto>> CreateDeliveryAsync(CreateDeliveryDto delivery)
    {
        var json = JsonSerializer.Serialize(delivery, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/v1/Deliveries", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<DeliveryResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task<ApiResponse<DeliveryResponseDto>> UpdateDeliveryAsync(Guid id, UpdateDeliveryDto delivery)
    {
        var json = JsonSerializer.Serialize(delivery, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PutAsync($"/api/v1/Deliveries/{id}", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<DeliveryResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task DeleteDeliveryAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"/api/v1/Deliveries/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Inventory Event Methods
    public async Task<ApiResponse<PaginatedResult<InventoryEventResponseDto>>> GetInventoryEventsAsync(
        int page = 1,
        int pageSize = 20,
        int? eventType = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? sortBy = null,
        string? sortOrder = null)
    {
        var queryParams = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };
        
        if (eventType.HasValue) queryParams.Add($"eventType={eventType}");
        if (startDate.HasValue) queryParams.Add($"startDate={startDate:O}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate:O}");
        if (!string.IsNullOrEmpty(sortBy)) queryParams.Add($"sortBy={sortBy}");
        if (!string.IsNullOrEmpty(sortOrder)) queryParams.Add($"sortOrder={sortOrder}");

        var url = $"/api/v1/InventoryEvents?{string.Join("&", queryParams)}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<PaginatedResult<InventoryEventResponseDto>>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<InventoryEventResponseDto>> GetInventoryEventByIdAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"/api/v1/InventoryEvents/{id}");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<InventoryEventResponseDto>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<InventoryEventResponseDto>> CreateInventoryEventAsync(CreateInventoryEventDto inventoryEvent)
    {
        var json = JsonSerializer.Serialize(inventoryEvent, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/v1/InventoryEvents", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<InventoryEventResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task<ApiResponse<InventoryEventResponseDto>> UpdateInventoryEventAsync(Guid id, UpdateInventoryEventDto inventoryEvent)
    {
        var json = JsonSerializer.Serialize(inventoryEvent, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PutAsync($"/api/v1/InventoryEvents/{id}", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<InventoryEventResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task DeleteInventoryEventAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"/api/v1/InventoryEvents/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Product Methods
    public async Task<ApiResponse<PaginatedResult<ProductResponseDto>>> GetProductsAsync(
        int page = 1,
        int pageSize = 20,
        string? search = null,
        int? productType = null,
        string? sortBy = null,
        string? sortOrder = null)
    {
        var queryParams = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };
        
        if (!string.IsNullOrEmpty(search)) queryParams.Add($"search={Uri.EscapeDataString(search)}");
        if (productType.HasValue) queryParams.Add($"productType={productType}");
        if (!string.IsNullOrEmpty(sortBy)) queryParams.Add($"sortBy={sortBy}");
        if (!string.IsNullOrEmpty(sortOrder)) queryParams.Add($"sortOrder={sortOrder}");

        var url = $"/api/v1/Products?{string.Join("&", queryParams)}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<PaginatedResult<ProductResponseDto>>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<List<ProductSearchResultDto>>> SearchProductsAsync(string query, int maxResults = 10)
    {
        var url = $"/api/v1/Products/search?q={Uri.EscapeDataString(query)}&maxResults={maxResults}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<List<ProductSearchResultDto>>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<ProductResponseDto>> GetProductByIdAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"/api/v1/Products/{id}");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<ProductResponseDto>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<ProductResponseDto>> CreateProductAsync(CreateProductDto product)
    {
        var json = JsonSerializer.Serialize(product, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/v1/Products", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<ProductResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task<ApiResponse<ProductResponseDto>> UpdateProductAsync(Guid id, UpdateProductDto product)
    {
        var json = JsonSerializer.Serialize(product, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PutAsync($"/api/v1/Products/{id}", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<ProductResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task DeleteProductAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"/api/v1/Products/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Sale Methods
    public async Task<ApiResponse<PaginatedResult<SaleResponseDto>>> GetSalesAsync(
        int page = 1,
        int pageSize = 20,
        Guid? productId = null,
        int? paymentMethod = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? sortBy = null,
        string? sortOrder = null)
    {
        var queryParams = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };
        
        if (productId.HasValue) queryParams.Add($"productId={productId}");
        if (paymentMethod.HasValue) queryParams.Add($"paymentMethod={paymentMethod}");
        if (startDate.HasValue) queryParams.Add($"startDate={startDate:O}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate:O}");
        if (!string.IsNullOrEmpty(sortBy)) queryParams.Add($"sortBy={sortBy}");
        if (!string.IsNullOrEmpty(sortOrder)) queryParams.Add($"sortOrder={sortOrder}");

        var url = $"/api/v1/Sales?{string.Join("&", queryParams)}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<PaginatedResult<SaleResponseDto>>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<SaleResponseDto>> GetSaleByIdAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"/api/v1/Sales/{id}");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<SaleResponseDto>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<CogsPreviewResponseDto>> PreviewCogsAsync(Guid productId, int quantity = 1)
    {
        var url = $"/api/v1/Sales/preview-cogs/{productId}?quantity={quantity}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<CogsPreviewResponseDto>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<SaleResponseDto>> CreateSaleAsync(CreateSaleDto sale)
    {
        var json = JsonSerializer.Serialize(sale, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/v1/Sales", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<SaleResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task<ApiResponse<SaleResponseDto>> UpdateSaleAsync(Guid id, UpdateSaleDto sale)
    {
        var json = JsonSerializer.Serialize(sale, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PutAsync($"/api/v1/Sales/{id}", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<SaleResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task DeleteSaleAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"/api/v1/Sales/{id}");
        response.EnsureSuccessStatusCode();
    }

    // TCG Player Pricing Snapshot Methods
    public async Task<ApiResponse<PaginatedResult<TcgPlayerPricingSnapshotResponseDto>>> GetTcgPlayerPricingSnapshotsAsync(
        int page = 1,
        int pageSize = 20,
        Guid? productId = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? sortBy = null,
        string? sortOrder = null)
    {
        var queryParams = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };
        
        if (productId.HasValue) queryParams.Add($"productId={productId}");
        if (startDate.HasValue) queryParams.Add($"startDate={startDate:O}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate:O}");
        if (!string.IsNullOrEmpty(sortBy)) queryParams.Add($"sortBy={sortBy}");
        if (!string.IsNullOrEmpty(sortOrder)) queryParams.Add($"sortOrder={sortOrder}");

        var url = $"/api/v1/TcgPlayerPricingSnapshots?{string.Join("&", queryParams)}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<PaginatedResult<TcgPlayerPricingSnapshotResponseDto>>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<List<TcgPlayerPricingSnapshotResponseDto>>> GetTcgPlayerPricingSnapshotsByProductAsync(Guid productId)
    {
        var response = await _httpClient.GetAsync($"/api/v1/TcgPlayerPricingSnapshots/product/{productId}");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<List<TcgPlayerPricingSnapshotResponseDto>>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<TcgPlayerPricingSnapshotResponseDto>> GetTcgPlayerPricingSnapshotByIdAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"/api/v1/TcgPlayerPricingSnapshots/{id}");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<TcgPlayerPricingSnapshotResponseDto>>(content, _jsonOptions)!;
    }

    public async Task<ApiResponse<TcgPlayerPricingSnapshotResponseDto>> CreateTcgPlayerPricingSnapshotAsync(CreateTcgPlayerPricingSnapshotDto snapshot)
    {
        var json = JsonSerializer.Serialize(snapshot, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/v1/TcgPlayerPricingSnapshots", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<TcgPlayerPricingSnapshotResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task<ApiResponse<TcgPlayerPricingSnapshotResponseDto>> UpdateTcgPlayerPricingSnapshotAsync(Guid id, UpdateTcgPlayerPricingSnapshotDto snapshot)
    {
        var json = JsonSerializer.Serialize(snapshot, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PutAsync($"/api/v1/TcgPlayerPricingSnapshots/{id}", content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiResponse<TcgPlayerPricingSnapshotResponseDto>>(responseContent, _jsonOptions)!;
    }

    public async Task DeleteTcgPlayerPricingSnapshotAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"/api/v1/TcgPlayerPricingSnapshots/{id}");
        response.EnsureSuccessStatusCode();
    }
}
