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

    [Fact]
    public void Envelope_OrderAckRoundTrip_DogruJsonUretir()
    {
        var ack = new OrderAckPayload
        {
            ClientOrderId = "ACC-0017-000482",
            OrderId = "IZMT-000091233",
            Sequence = 91233
        };

        var envelope = new Envelope
        {
            Type = "ORDER_ACK",
            MessageId = "msg-ack-1",
            AccountId = "ACC-0017",
            Payload = JsonSerializer.SerializeToElement(ack)
        };

        var json = JsonSerializer.Serialize(envelope);
        var roundTrip = JsonSerializer.Deserialize<Envelope>(json);
        Assert.NotNull(roundTrip);
        Assert.Equal("ORDER_ACK", roundTrip.Type);
        Assert.Equal("ACC-0017", roundTrip.AccountId);

        var parsed = roundTrip.Payload.Deserialize<OrderAckPayload>();
        Assert.NotNull(parsed);
        Assert.Equal("ACC-0017-000482", parsed.ClientOrderId);
        Assert.Equal("IZMT-000091233", parsed.OrderId);
        Assert.Equal(91233L, parsed.Sequence);
    }

    [Fact]
    public void Envelope_ExecutionJson_Ek1OrnegiDogruAyristirilirVeYazilir()
    {
        var json = """
        {
          "type": "EXECUTION",
          "messageId": "9f0c2d71-3e8a-4b5f-a1c6-7d2e4b8f9c03",
          "accountId": "ACC-0017",
          "payload": {
            "orderId": "IZMT-000091233",
            "clientOrderId": "ACC-0017-000482",
            "tradeId": "T-IZMT-0000412",
            "price": 1250,
            "quantity": 100,
            "remainingQuantity": 200,
            "role": "TAKER"
          }
        }
        """;

        var envelope = JsonSerializer.Deserialize<Envelope>(json);
        Assert.NotNull(envelope);
        Assert.Equal("EXECUTION", envelope.Type);
        Assert.Equal("ACC-0017", envelope.AccountId);

        var exec = envelope.Payload.Deserialize<ExecutionPayload>();
        Assert.NotNull(exec);
        Assert.Equal("IZMT-000091233", exec.OrderId);
        Assert.Equal("ACC-0017-000482", exec.ClientOrderId);
        Assert.Equal("T-IZMT-0000412", exec.TradeId);
        Assert.Equal(1250L, exec.Price);
        Assert.Equal(100L, exec.Quantity);
        Assert.Equal(200L, exec.RemainingQuantity);
        Assert.Equal("TAKER", exec.Role);

        var serialized = JsonSerializer.Serialize(new Envelope
        {
            Type = envelope.Type,
            MessageId = envelope.MessageId,
            AccountId = envelope.AccountId,
            Payload = JsonSerializer.SerializeToElement(exec)
        });
        using var doc = JsonDocument.Parse(serialized);
        var p = doc.RootElement.GetProperty("payload");
        Assert.Equal("T-IZMT-0000412", p.GetProperty("tradeId").GetString());
        Assert.Equal(1250L, p.GetProperty("price").GetInt64());
        Assert.Equal(100L, p.GetProperty("quantity").GetInt64());
        Assert.Equal(200L, p.GetProperty("remainingQuantity").GetInt64());
        Assert.Equal("TAKER", p.GetProperty("role").GetString());
    }

    [Fact]
    public void Envelope_OrderDoneRoundTrip_DogruJsonUretir()
    {
        var done = new OrderDonePayload
        {
            OrderId = "IZMT-000091233",
            Reason = "FILLED"
        };

        var envelope = new Envelope
        {
            Type = "ORDER_DONE",
            MessageId = "msg-done-1",
            AccountId = "ACC-0017",
            Payload = JsonSerializer.SerializeToElement(done)
        };

        var json = JsonSerializer.Serialize(envelope);
        var roundTrip = JsonSerializer.Deserialize<Envelope>(json);
        Assert.NotNull(roundTrip);
        Assert.Equal("ORDER_DONE", roundTrip.Type);

        var parsed = roundTrip.Payload.Deserialize<OrderDonePayload>();
        Assert.NotNull(parsed);
        Assert.Equal("IZMT-000091233", parsed.OrderId);
        Assert.Equal("FILLED", parsed.Reason);
    }
}
