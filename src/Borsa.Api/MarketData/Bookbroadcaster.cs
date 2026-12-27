// IHubContext ve SendAsync buradan gelir
using Microsoft.AspNetCore.SignalR;

namespace Borsa.Api.MarketData;

// BackgroundService: uygulama açıkken arka planda çalışır
public class BookBroadcaster : BackgroundService
{
    // İki yayın arası süre: saniyede 10 yayın
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(100);

    private readonly IHubContext<MarketDataHub> _hub;
    private readonly IMarketDataPublisher _publisher;

    public BookBroadcaster(IHubContext<MarketDataHub> hub, IMarketDataPublisher publisher)
    {
        _hub = hub;
        _publisher = publisher;
    }

    // Uygulama başlarken bir kez çağrılır
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Her 100 ms'de bir "tık" üreten zamanlayıcı
        using var timer = new PeriodicTimer(Interval);

        try
        {
            // Uygulama kapanana kadar her tıkta çalış
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                foreach (var symbol in MarketSymbols.All)
                {
                    var snapshot = _publisher.GetSnapshot(symbol);

                    // Yalnızca bu hisseyi izleyenlere gönder
                    await _hub.Clients.Group(symbol)
                        .SendAsync("BookSnapshot", snapshot, stoppingToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Uygulama kapanırken beklenen durum, hata değil
        }
    }
}