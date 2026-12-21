using System.Text.Json;
using Borsa.Api.Gateway;

namespace Borsa.Tests.Gateway;

public class SimulatorMessagesTests
{
    [Fact]
    public void Envelope_NewOrderJson_DogruAyristirilir()
    {
        var json = """
        {
          "type": "NEW_ORDER",
          "messageId": "e2b8f4a0-6c1d-4f3e-9a7b-3d5c8e1f0a24",
          "accountId": "ACC-0017",
          "payload": {
            "clientOrderId": "ACC-0017-000482",
            "symbol": "IZMT",
            "side": "BUY",
            "type": "LIMIT",
            "price": 1250,
            "quantity": 300
          }
        }
        """;

        var envelope = JsonSerializer.Deserialize<Envelope>(json);

        Assert.NotNull(envelope);
        Assert.Equal("NEW_ORDER", envelope.Type);
        Assert.Equal("ACC-0017", envelope.AccountId);

        var order = envelope.Payload.Deserialize<NewOrderPayload>();
        Assert.NotNull(order);
        Assert.Equal("ACC-0017-000482", order.ClientOrderId);
        Assert.Equal("IZMT", order.Symbol);
        Assert.Equal("BUY", order.Side);
        Assert.Equal("LIMIT", order.Type);
        Assert.Equal(1250L, order.Price);
        Assert.Equal(300L, order.Quantity);
    }

    [Fact]
    public void Envelope_OrderRejectSerialize_DogruJsonUretir()
    {
        var reject = new OrderRejectPayload
        {
            ClientOrderId = "ACC-0017-000482",
            Reason = "SYSTEM_BUSY"
        };

        var envelope = new Envelope
        {
            Type = "ORDER_REJECT",
            MessageId = "msg-123",
            AccountId = "ACC-0017",
            Payload = JsonSerializer.SerializeToElement(reject)
        };

        var json = JsonSerializer.Serialize(envelope);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.Equal("ORDER_REJECT", root.GetProperty("type").GetString());
        Assert.Equal("msg-123", root.GetProperty("messageId").GetString());
        Assert.Equal("ACC-0017", root.GetProperty("accountId").GetString());
        Assert.Equal("ACC-0017-000482", root.GetProperty("payload").GetProperty("clientOrderId").GetString());
        Assert.Equal("SYSTEM_BUSY", root.GetProperty("payload").GetProperty("reason").GetString());
    }

    [Fact]
    public void Envelope_AccountIdNull_JsonaYazilmaz()
    {
        var envelope = new Envelope
        {
            Type = "SUBSCRIBE",
            MessageId = "msg-456",
            AccountId = null,
            Payload = JsonSerializer.SerializeToElement(new { symbols = new[] { "IZMT" } })
        };

        var json = JsonSerializer.Serialize(envelope);
        using var doc = JsonDocument.Parse(json);

        Assert.False(doc.RootElement.TryGetProperty("accountId", out _));
    }
}
