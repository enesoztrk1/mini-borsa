using Borsa.Core.Accounts;
using Borsa.Core.Models;
using Xunit;

namespace Borsa.Tests.Accounts;

public class OrderFieldValidatorTests
{
    // Her testte kullanılan düzgün bir emir; test sadece bir şeyini bozar
    private static Order ValidOrder() => new()
    {
        AccountId = "ACC-0001",
        ClientOrderId = "ACC-0001-000001",
        Symbol = "IZMT",
        Type = OrderType.Limit,
        Price = 1250,
        Quantity = 100
    };

    [Fact]
    public void Validate_GecerliEmir_NullDoner()
    {
        Assert.Null(OrderFieldValidator.Validate(ValidOrder()));
    }

    // Theory: aynı test, her InlineData satırı için bir kez çalışır
    [Theory]
    [InlineData(0L)]
    [InlineData(1_000_001L)]
    public void Validate_AdetSinirDisi_InvalidOrder(long quantity)
    {
        var order = ValidOrder();
        order.Quantity = quantity;

        Assert.Equal(RejectReason.InvalidOrder, OrderFieldValidator.Validate(order));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0L)]
    [InlineData(100_000_001L)]
    public void Validate_LimitFiyatHatali_InvalidOrder(long? price)
    {
        var order = ValidOrder();
        order.Price = price;

        Assert.Equal(RejectReason.InvalidOrder, OrderFieldValidator.Validate(order));
    }

    [Fact]
    public void Validate_MarketEmirdeFiyat_InvalidOrder()
    {
        var order = ValidOrder();
        order.Type = OrderType.Market; // fiyat hâlâ 1250

        Assert.Equal(RejectReason.InvalidOrder, OrderFieldValidator.Validate(order));
    }

    [Fact]
    public void Validate_BilinmeyenHisse_UnknownSymbol()
    {
        var order = ValidOrder();
        order.Symbol = "ABCD";

        Assert.Equal(RejectReason.UnknownSymbol, OrderFieldValidator.Validate(order));
    }
}