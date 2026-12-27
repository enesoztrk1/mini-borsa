// Bu dosya, piyasa verisinin TypeScript tiplerini tek bir yerde toplar.
// DİKKAT: Bu tipler geçicidir. Gerçek .NET backend sözleşmesi belli olunca
// yalnızca bu dosyayı güncellemek yeterli olsun diye hepsi burada duruyor.

// Panelde izlenebilen hisse kodları. Başka bir metin yazılırsa TypeScript hata verir.
export type SymbolCode = "KRFZ" | "IZMT" | "GBZE" | "DRCE" | "KRMS";

// Hisse seçicide gösterilecek kodların listesi.
// Tip yalnızca derleme anında vardır; ekranda döngü kurabilmek için gerçek bir dizi de gerekir.
export const SYMBOL_CODES: SymbolCode[] = ["KRFZ", "IZMT", "GBZE", "DRCE", "KRMS"];

// Emir defterindeki tek bir fiyat kademesi.
export interface PriceLevel {
  // Fiyat KURUŞ cinsinden tam sayıdır (ör. 28550 = 285,50 TL).
  // Ondalıklı sayı kullanmıyoruz çünkü 0.1 + 0.2 gibi işlemler yuvarlama hatası üretir.
  price: number;
  // Bu fiyattaki toplam adet (tam sayı).
  quantity: number;
}

// Bir hissenin emir defterinin belli bir andaki tam görüntüsü.
export interface BookSnapshot {
  // Görüntünün hangi hisseye ait olduğu.
  symbol: SymbolCode;
  // Alış kademeleri. Sıralı gelmesi garanti DEĞİLDİR; sıralamayı prepareOrderBook yapar.
  bids: PriceLevel[];
  // Satış kademeleri. Sıralı gelmesi garanti DEĞİLDİR; sıralamayı prepareOrderBook yapar.
  asks: PriceLevel[];
}
