namespace Borsa.Core.Models;

// Kasa fişi gibi: gerçekleşmiş işlem sonradan değişmemeli, bu yüzden record.
public record Trade(
    string TradeId,         // her işlemi ayırt eden numara
    string Symbol,          // hisse, ör. IZMT
    long Price,             // kuruş; bekleyen (maker) emrin fiyatı
    long Quantity,          // el değiştiren adet
    string BuyOrderId,      // hangi alış emri eşleşti
    string SellOrderId,     // hangi satış emri eşleşti
    string BuyAccountId,    // hisseyi alan, parayı ödeyen hesap
    string SellAccountId,   // hisseyi satan, parayı alan hesap
    Side TakerSide);        // sonradan gelen tarafın yönü