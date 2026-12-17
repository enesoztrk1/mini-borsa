namespace Borsa.Api.MarketData;
public class MarketDataPublisher: IMarketDataPublisher //arayuzu uygular
{
    public void PublishTrade(Trade trade)
    {
        Console.WriteLine($"Trade: {trade}");// terminale yaz
    }

    public void PublishBookChange(string symbol, BookChange change)
    {
        Console.WriteLine($"BookChange {symbol}: {change}");
    }

    public BookSnapshot GetSnapshot(string symbol)// bak
    {
        throw new NotImplementedException();// bu kisim henuz yazilmadi
    }
}