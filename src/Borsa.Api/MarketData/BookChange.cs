// Side tipi ortak modellerde olduğu için içeri alıyoruz
using Borsa.Core.Models;

namespace Borsa.Api.MarketData;

// GEÇİCİ TİP: defterdeki tek bir kademe değişikliği. Leyla ile netleşecek.
// Side: alış mı satış tarafı mı
// Price: değişen kademenin fiyatı (kuruş)
// Quantity: o kademedeki YENİ toplam adet; 0 ise kademe silinmiş demek
public record BookChange(Side Side, long Price, long Quantity);