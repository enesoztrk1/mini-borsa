namespace Borsa.Api.MarketData;
public interface IMarketDataPublisher
{
    void PublishTrade(Trade trade);                           // her islem ayri
    void PublishBookChange(string symbol, BookChange change); // birlestirilebilir
    BookSnapshot GetSnapshot(string symbol);                  // en iyi 10 kademe
}