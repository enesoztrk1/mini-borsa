// Hub dışından mesaj göndermek için
using Microsoft.AspNetCore.SignalR;
// Trade tipi için
using Borsa.Core.Models;

namespace Borsa.Api.MarketData;

public class MarketDataPublisher : IMarketDataPublisher
{
    // Panellere mesaj göndermemizi sağlayan nesne
    private readonly IHubContext<MarketDataHub> _hub;

    // Şimdilik defter verisinin geldiği sahte kaynak
    private readonly DemoBookSource _demoBook;

    // Defteri değişen hisseler
    private readonly HashSet<string> _dirtySymbols = new();

    // Listeye aynı anda iki iş parçacığı dokunmasın diye kilit
    private readonly object _dirtyLock = new();

    // Gerekli nesneleri ASP.NET Core kendisi verir
    public MarketDataPublisher(IHubContext<MarketDataHub> hub, DemoBookSource demoBook)
    {
        _hub = hub;
        _demoBook = demoBook;
    }

    public void PublishTrade(Trade trade)
    {
        // Hesap ve emir kimliklerini bilerek koymuyoruz: başkaları görmemeli
        var message = new
        {
            trade.TradeId,
            trade.Symbol,
            trade.Price,
            trade.Quantity,
            TakerSide = trade.TakerSide.ToString(), // "Buy" ya da "Sell" yazısı
        };

        // Yalnızca o hisseyi izleyenlere gönder; "_ =" sonucu beklemiyoruz demek
        _ = _hub.Clients.Group(trade.Symbol).SendAsync("Trade", message);

        // TODO: simülatöre gönderim, Gateway bağlanınca
    }

    public void PublishBookChange(string symbol, BookChange change)
    {
        // Şimdilik yalnızca "bu hisse değişti" diye işaretliyoruz
        lock (_dirtyLock)
        {
            _dirtySymbols.Add(symbol); // aynı kod iki kez eklenmez
        }

        // TODO: değişikliği gerçek deftere uygula ve simülatöre gönder
    }

    public BookSnapshot GetSnapshot(string symbol)
    {
        // Motor hazır olunca yalnızca bu satır değişecek
        return _demoBook.GetSnapshot(symbol);
    }
}