using System.Text.Json;
using System.Text.Json.Serialization;

namespace Borsa.Api.Gateway;

/// <summary>
/// Simülatör ile borsa arasında gidip gelen tüm WebSocket mesajlarının ortak zarfı (Ek 1 §2).
/// </summary>
public class Envelope
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("messageId")]
    public string MessageId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("accountId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccountId { get; set; }

    [JsonPropertyName("payload")]
    public JsonElement Payload { get; set; }
}
