// Trade tipi ortak modellerde
using Borsa.Core.Models;

namespace Borsa.Api.MarketData;

// Motorun piyasa verisini duyurmak için kullanacağı arayüz.
// Motor yalnızca bunu bilir; SignalR'ı ya da paneli bilmesi gerekmez.
public interface IMarketDataPublisher
{
    // Gerçekleşen işlem: her biri ayrı gönderilir, birleştirilmez
    void PublishTrade(Trade trade);

    // Defter değişikliği: birleştirilebilir
    void PublishBookChange(string symbol, BookChange change);

    // Güncel defter: her tarafta en iyi 10 kademe
    BookSnapshot GetSnapshot(string symbol);
}