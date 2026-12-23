using Borsa.Core.Models;
using Xunit;

namespace Borsa.Tests.Matching;

public class TradeTests
{
    [Fact]
    public void Trade_AyniDegerlerle_EsitSayilir()
    {
        var first = new Trade("T-1", "IZMT", 1250, 30, "O-2", "O-1", "Ece", "Ali", Side.Buy);
        var second = new Trade("T-1", "IZMT", 1250, 30, "O-2", "O-1", "Ece", "Ali", Side.Buy);

        Assert.Equal(first, second);
        Assert.Equal("Ece", first.BuyAccountId);
        Assert.Equal("Ali", first.SellAccountId);
    }
}