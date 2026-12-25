// Eşleştirme motoru hazır olana kadar SAHTE defter üreten sınıf.
namespace Borsa.Api.MarketData;

public class DemoBookSource
{
    // Her tarafta kaç kademe üretileceği
    private const int LevelCount = 10;

    // İki kademe arasındaki fiyat farkı: 5 kuruş
    private const long Tick = 5;

    // Her hissenin sahte orta fiyatı (kuruş)
    private static readonly Dictionary<string, long> MidPrices = new()
    {
        ["KRFZ"] = 1250,
        ["IZMT"] = 4820,
        ["GBZE"] = 730,
        ["DRCE"] = 15600,
        ["KRMS"] = 2915,
    };

    // İstenen hisse için sahte bir defter görüntüsü üretir
    public BookSnapshot GetSnapshot(string symbol)
    {
        // Kademeleri biriktireceğimiz boş listeler
        var bids = new List<PriceLevel>();
        var asks = new List<PriceLevel>();

        // Hisse sözlükte yoksa boş defter dön
        if (!MidPrices.TryGetValue(symbol, out var mid))
        {
            return new BookSnapshot(symbol, bids, asks);
        }

        // Her adımda bir alış ve bir satış kademesi ekle
        for (var i = 1; i <= LevelCount; i++)
        {
            // Alışlar orta fiyatın altında, satışlar üstünde
            var bidPrice = mid - i * Tick;
            var askPrice = mid + i * Tick;

            // Adetler rastgele: panelde değişim gözle görülsün
            bids.Add(new PriceLevel(bidPrice, Random.Shared.Next(100, 1000)));
            asks.Add(new PriceLevel(askPrice, Random.Shared.Next(100, 1000)));
        }

        return new BookSnapshot(symbol, bids, asks);
    }
}