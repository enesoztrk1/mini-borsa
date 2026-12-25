// Panele gönderilen emir defteri görüntüsünün veri tipleri.
namespace Borsa.Api.MarketData;

// Defterdeki tek bir fiyat kademesi.
// Price: KURUŞ cinsinden fiyat (12,50 TL = 1250). Quantity: o fiyattaki toplam adet.
public record PriceLevel(long Price, long Quantity);

// Bir hissenin belli bir andaki defter görüntüsü.
// Bids: alışlar, en yüksek fiyat başta. Asks: satışlar, en düşük fiyat başta.
public record BookSnapshot(
    string Symbol,
    IReadOnlyList<PriceLevel> Bids,
    IReadOnlyList<PriceLevel> Asks);