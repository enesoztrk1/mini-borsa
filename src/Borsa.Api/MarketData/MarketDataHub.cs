// Hub ve HubException buradan gelir
using Microsoft.AspNetCore.SignalR;

namespace Borsa.Api.MarketData;

// Panelin bağlandığı SignalR hub'ı
public class MarketDataHub : Hub
{
    // Defter görüntüsünü istediğimiz arayüz
    private readonly IMarketDataPublisher _publisher;

    public MarketDataHub(IMarketDataPublisher publisher)
    {
        _publisher = publisher;
    }

    // Panel bir hisseyi izlemek istediğinde çağırır
    public async Task Subscribe(string symbol)
    {
        // Olmayan bir hisse istenirse reddet
        if (!MarketSymbols.IsValid(symbol))
        {
            throw new HubException($"Bilinmeyen hisse kodu: {symbol}");
        }

        // Bağlantıyı o hissenin grubuna ekle
        await Groups.AddToGroupAsync(Context.ConnectionId, symbol);

        // Güncel görüntüyü yalnızca isteyene hemen gönder
        await Clients.Caller.SendAsync("BookSnapshot", _publisher.GetSnapshot(symbol));
    }

    // Panel hisseyi izlemeyi bıraktığında çağırır
    public async Task Unsubscribe(string symbol)
    {
        if (!MarketSymbols.IsValid(symbol))
        {
            throw new HubException($"Bilinmeyen hisse kodu: {symbol}");
        }

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, symbol);
    }
}