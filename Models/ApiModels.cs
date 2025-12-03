using System.Text.Json.Serialization;

namespace RiftboundEmporiumMCP.Models;

// Response wrapper classes
public class ApiResponse<T>
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    
    [JsonPropertyName("data")]
    public T? Data { get; set; }
    
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
}

public class PaginatedResult<T>
{
    [JsonPropertyName("data")]
    public List<T>? Data { get; set; }
    
    [JsonPropertyName("pagination")]
    public PaginationMetadata? Pagination { get; set; }
}

public class PaginationMetadata
{
    [JsonPropertyName("currentPage")]
    public int CurrentPage { get; set; }
    
    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }
    
    [JsonPropertyName("totalPages")]
    public int TotalPages { get; set; }
    
    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }
    
    [JsonPropertyName("hasNext")]
    public bool HasNext { get; set; }
    
    [JsonPropertyName("hasPrevious")]
    public bool HasPrevious { get; set; }
}

// Delivery Models
public class DeliveryResponseDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("distributor")]
    public string? Distributor { get; set; }
    
    [JsonPropertyName("invoiceTotal")]
    public double InvoiceTotal { get; set; }
    
    [JsonPropertyName("partnerProductCost")]
    public double PartnerProductCost { get; set; }
    
    [JsonPropertyName("partnerProductQuantity")]
    public int PartnerProductQuantity { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
    
    [JsonPropertyName("deliveryProducts")]
    public List<DeliveryProductResponseDto>? DeliveryProducts { get; set; }
}

public class DeliveryProductResponseDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("deliveryId")]
    public Guid DeliveryId { get; set; }
    
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("productName")]
    public string? ProductName { get; set; }
    
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
    
    [JsonPropertyName("distributorPrice")]
    public double DistributorPrice { get; set; }
    
    [JsonPropertyName("partnerFee")]
    public bool PartnerFee { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
}

public class CreateDeliveryDto
{
    [JsonPropertyName("distributor")]
    public int Distributor { get; set; }
    
    [JsonPropertyName("invoiceTotal")]
    public double InvoiceTotal { get; set; }
    
    [JsonPropertyName("partnerProductCost")]
    public double PartnerProductCost { get; set; }
    
    [JsonPropertyName("partnerProductQuantity")]
    public int PartnerProductQuantity { get; set; }
    
    [JsonPropertyName("deliveryProducts")]
    public List<CreateDeliveryProductDto>? DeliveryProducts { get; set; }
}

public class CreateDeliveryProductDto
{
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
    
    [JsonPropertyName("distributorPrice")]
    public double DistributorPrice { get; set; }
    
    [JsonPropertyName("partnerFee")]
    public bool PartnerFee { get; set; }
}

public class UpdateDeliveryDto
{
    [JsonPropertyName("distributor")]
    public int? Distributor { get; set; }
    
    [JsonPropertyName("invoiceTotal")]
    public double? InvoiceTotal { get; set; }
    
    [JsonPropertyName("partnerProductCost")]
    public double? PartnerProductCost { get; set; }
    
    [JsonPropertyName("partnerProductQuantity")]
    public int? PartnerProductQuantity { get; set; }
}

// Inventory Event Models
public class InventoryEventResponseDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("type")]
    public string? Type { get; set; }
    
    [JsonPropertyName("eventDate")]
    public DateTime EventDate { get; set; }
    
    [JsonPropertyName("note")]
    public string? Note { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
    
    [JsonPropertyName("inventoryEventProducts")]
    public List<InventoryEventProductResponseDto>? InventoryEventProducts { get; set; }
}

public class InventoryEventProductResponseDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("inventoryEventId")]
    public Guid InventoryEventId { get; set; }
    
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("productName")]
    public string? ProductName { get; set; }
    
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
}

public class CreateInventoryEventDto
{
    [JsonPropertyName("type")]
    public int Type { get; set; }
    
    [JsonPropertyName("eventDate")]
    public DateTime EventDate { get; set; }
    
    [JsonPropertyName("note")]
    public string? Note { get; set; }
    
    [JsonPropertyName("inventoryEventProducts")]
    public List<CreateInventoryEventProductDto>? InventoryEventProducts { get; set; }
}

public class CreateInventoryEventProductDto
{
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
}

public class UpdateInventoryEventDto
{
    [JsonPropertyName("type")]
    public int? Type { get; set; }
    
    [JsonPropertyName("eventDate")]
    public DateTime? EventDate { get; set; }
    
    [JsonPropertyName("note")]
    public string? Note { get; set; }
}

// Product Models
public class ProductResponseDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("productType")]
    public string? ProductType { get; set; }
    
    [JsonPropertyName("tcgPlayerUrl")]
    public string? TcgPlayerUrl { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("releaseDate")]
    public DateTime? ReleaseDate { get; set; }
    
    [JsonPropertyName("suggestedRetailPrice")]
    public double? SuggestedRetailPrice { get; set; }
    
    [JsonPropertyName("localPrice")]
    public double? LocalPrice { get; set; }
    
    [JsonPropertyName("latestTcgPlayerPrice")]
    public double? LatestTcgPlayerPrice { get; set; }
    
    [JsonPropertyName("latestPriceDate")]
    public DateTime? LatestPriceDate { get; set; }
    
    [JsonPropertyName("quantityOnHand")]
    public int QuantityOnHand { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class ProductSearchResultDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("productType")]
    public string? ProductType { get; set; }
}

public class CreateProductDto
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("productType")]
    public int ProductType { get; set; }
    
    [JsonPropertyName("tcgPlayerUrl")]
    public string? TcgPlayerUrl { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("releaseDate")]
    public DateTime? ReleaseDate { get; set; }
    
    [JsonPropertyName("suggestedRetailPrice")]
    public double? SuggestedRetailPrice { get; set; }
    
    [JsonPropertyName("localPrice")]
    public double? LocalPrice { get; set; }
}

public class UpdateProductDto
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("productType")]
    public int? ProductType { get; set; }
    
    [JsonPropertyName("tcgPlayerUrl")]
    public string? TcgPlayerUrl { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("releaseDate")]
    public DateTime? ReleaseDate { get; set; }
    
    [JsonPropertyName("suggestedRetailPrice")]
    public double? SuggestedRetailPrice { get; set; }
    
    [JsonPropertyName("localPrice")]
    public double? LocalPrice { get; set; }
}

// Sale Models
public class SaleResponseDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("productName")]
    public string? ProductName { get; set; }
    
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
    
    [JsonPropertyName("paymentMethod")]
    public string? PaymentMethod { get; set; }
    
    [JsonPropertyName("customerName")]
    public string? CustomerName { get; set; }
    
    [JsonPropertyName("shippingVendor")]
    public string? ShippingVendor { get; set; }
    
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }
    
    [JsonPropertyName("saleDate")]
    public DateTime SaleDate { get; set; }
    
    [JsonPropertyName("grossRevenue")]
    public double GrossRevenue { get; set; }
    
    [JsonPropertyName("shippingAmount")]
    public double? ShippingAmount { get; set; }
    
    [JsonPropertyName("fees")]
    public double Fees { get; set; }
    
    [JsonPropertyName("costOfGoodsSold")]
    public double CostOfGoodsSold { get; set; }
    
    [JsonPropertyName("grossProfit")]
    public double GrossProfit { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class CreateSaleDto
{
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
    
    [JsonPropertyName("paymentMethod")]
    public int PaymentMethod { get; set; }
    
    [JsonPropertyName("customerName")]
    public string? CustomerName { get; set; }
    
    [JsonPropertyName("shippingVendor")]
    public int? ShippingVendor { get; set; }
    
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }
    
    [JsonPropertyName("saleDate")]
    public DateTime SaleDate { get; set; }
    
    [JsonPropertyName("grossRevenue")]
    public double GrossRevenue { get; set; }
    
    [JsonPropertyName("shippingAmount")]
    public double? ShippingAmount { get; set; }
    
    [JsonPropertyName("fees")]
    public double Fees { get; set; }
}

public class UpdateSaleDto
{
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }
    
    [JsonPropertyName("paymentMethod")]
    public int? PaymentMethod { get; set; }
    
    [JsonPropertyName("customerName")]
    public string? CustomerName { get; set; }
    
    [JsonPropertyName("shippingVendor")]
    public int? ShippingVendor { get; set; }
    
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }
    
    [JsonPropertyName("saleDate")]
    public DateTime? SaleDate { get; set; }
    
    [JsonPropertyName("grossRevenue")]
    public double? GrossRevenue { get; set; }
    
    [JsonPropertyName("shippingAmount")]
    public double? ShippingAmount { get; set; }
    
    [JsonPropertyName("fees")]
    public double? Fees { get; set; }
}

public class CogsPreviewResponseDto
{
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("requestedQuantity")]
    public int RequestedQuantity { get; set; }
    
    [JsonPropertyName("availableQuantity")]
    public int AvailableQuantity { get; set; }
    
    [JsonPropertyName("isAvailable")]
    public bool IsAvailable { get; set; }
    
    [JsonPropertyName("allocations")]
    public List<CogsAllocationDto>? Allocations { get; set; }
    
    [JsonPropertyName("totalCogs")]
    public double TotalCogs { get; set; }
}

public class CogsAllocationDto
{
    [JsonPropertyName("deliveryProductId")]
    public Guid DeliveryProductId { get; set; }
    
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
    
    [JsonPropertyName("distributorPrice")]
    public double DistributorPrice { get; set; }
    
    [JsonPropertyName("partnerFee")]
    public double PartnerFee { get; set; }
    
    [JsonPropertyName("unitCost")]
    public double UnitCost { get; set; }
    
    [JsonPropertyName("totalCost")]
    public double TotalCost { get; set; }
}

// TCG Player Pricing Snapshot Models
public class TcgPlayerPricingSnapshotResponseDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("productName")]
    public string? ProductName { get; set; }
    
    [JsonPropertyName("eventDate")]
    public DateTime EventDate { get; set; }
    
    [JsonPropertyName("tcgPlayerPrice")]
    public double? TcgPlayerPrice { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
}

public class CreateTcgPlayerPricingSnapshotDto
{
    [JsonPropertyName("productId")]
    public Guid ProductId { get; set; }
    
    [JsonPropertyName("eventDate")]
    public DateTime EventDate { get; set; }
    
    [JsonPropertyName("tcgPlayerPrice")]
    public double? TcgPlayerPrice { get; set; }
}

public class UpdateTcgPlayerPricingSnapshotDto
{
    [JsonPropertyName("eventDate")]
    public DateTime? EventDate { get; set; }
    
    [JsonPropertyName("tcgPlayerPrice")]
    public double? TcgPlayerPrice { get; set; }
}
