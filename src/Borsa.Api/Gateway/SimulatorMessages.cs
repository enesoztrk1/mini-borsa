using System.Text.Json.Serialization;

namespace Borsa.Api.Gateway;

/// <summary>
/// Bot -> Borsa: Yeni emir mesajı payload'ı (Ek 1 §4).
/// </summary>
public class NewOrderPayload
{
    [JsonPropertyName("clientOrderId")]
    public string ClientOrderId { get; set; } = string.Empty;

    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [JsonPropertyName("side")]
    public string Side { get; set; } = string.Empty; // BUY, SELL

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty; // LIMIT, MARKET

    [JsonPropertyName("price")]
    public long? Price { get; set; } // Kuruş; MARKET emirde null

    [JsonPropertyName("quantity")]
    public long Quantity { get; set; }
}

/// <summary>
/// Bot -> Borsa: Emir iptal mesajı payload'ı (Ek 1 §4).
/// </summary>
public class CancelOrderPayload
{
    [JsonPropertyName("orderId")]
    public string OrderId { get; set; } = string.Empty;
}

/// <summary>
/// Borsa -> Bot: Emir kabul cevabı (Ek 1 §5).
/// </summary>
public class OrderAckPayload
{
    [JsonPropertyName("clientOrderId")]
    public string ClientOrderId { get; set; } = string.Empty;

    [JsonPropertyName("orderId")]
    public string OrderId { get; set; } = string.Empty;

    [JsonPropertyName("sequence")]
    public long Sequence { get; set; }
}

/// <summary>
/// Borsa -> Bot: Emir ret cevabı (Ek 1 §5).
/// </summary>
public class OrderRejectPayload
{
    [JsonPropertyName("clientOrderId")]
    public string ClientOrderId { get; set; } = string.Empty;

    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty;
}

/// <summary>
/// Borsa -> Bot: İşlem (dolum) bildirimi (Ek 1 §5).
/// </summary>
public class ExecutionPayload
{
    [JsonPropertyName("orderId")]
    public string OrderId { get; set; } = string.Empty;

    [JsonPropertyName("clientOrderId")]
    public string ClientOrderId { get; set; } = string.Empty;

    [JsonPropertyName("tradeId")]
    public string TradeId { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public long Price { get; set; }

    [JsonPropertyName("quantity")]
    public long Quantity { get; set; }

    [JsonPropertyName("remainingQuantity")]
    public long RemainingQuantity { get; set; }

    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty; // MAKER, TAKER
}

/// <summary>
/// Borsa -> Bot: Emrin defterden çıkış bildirimi (Ek 1 §5).
/// </summary>
public class OrderDonePayload
{
    [JsonPropertyName("orderId")]
    public string OrderId { get; set; } = string.Empty;

    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty; // FILLED, CANCELLED, MARKET_REMAINDER_CANCELLED, SELF_TRADE
}

/// <summary>
/// Borsa -> Bot: İptal ret cevabı (Ek 1 §5).
/// </summary>
public class CancelRejectPayload
{
    [JsonPropertyName("orderId")]
    public string OrderId { get; set; } = string.Empty;

    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty; // NOT_FOUND, ALREADY_DONE
}
