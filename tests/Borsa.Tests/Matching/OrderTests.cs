using Borsa.Core.Models;
using Xunit;

namespace Borsa.Tests.Matching;

public class OrderTests
{
    [Fact]
    public void Price_MarketEmirde_BosKalir()
    {
        var order = new Order { Type = OrderType.Market, Quantity = 50 };

        Assert.Null(order.Price);
    }

    [Fact]
    public void RemainingQuantity_KismiSatista_QuantityDegismez()
    {
        var order = new Order { Quantity = 100, RemainingQuantity = 100 };

        order.RemainingQuantity -= 60;

        Assert.Equal(100, order.Quantity);
        Assert.Equal(40, order.RemainingQuantity);
    }
}