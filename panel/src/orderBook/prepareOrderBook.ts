// Bu dosya, ham emir defteri görüntüsünü EKRANA HAZIR hale getiren tek fonksiyonu içerir.
// Sıralama ve "en iyi 10 kademe" kuralı yalnızca burada uygulanır.
// Bileşenler bu fonksiyonun çıktısını olduğu gibi çizer; kendileri sıralama yapmaz.

import type { BookSnapshot, PriceLevel } from "../types/market";

// Her tarafta gösterilecek en fazla kademe sayısı.
export const VISIBLE_LEVEL_COUNT = 10;

// Ekranın çizmek için ihtiyaç duyduğu hazır veri.
export interface OrderBookView {
  // Alışlar: en yüksek fiyat en başta (azalan).
  bids: PriceLevel[];
  // Satışlar: en düşük fiyat en başta (artan).
  asks: PriceLevel[];
  // Görünen kademelerdeki en büyük adet. Derinlik çubuklarının oranı buna göre hesaplanır.
  maxQuantity: number;
}

// snapshot henüz gelmediyse (null) boş bir görünüm döndürür;
// böylece ekran veri beklerken de aynı düzeni çizebilir.
export function prepareOrderBook(snapshot: BookSnapshot | null): OrderBookView {
  if (snapshot === null) {
    return { bids: [], asks: [], maxQuantity: 0 };
  }

  // Önce kopyasını al ([...dizi]), sonra sırala.
  // Çünkü sort() diziyi yerinde değiştirir ve gelen veriyi bozmak istemiyoruz.
  const sortedBids = [...snapshot.bids];
  // Azalan sıra: b - a. En yüksek alış fiyatı en iyi alıştır.
  sortedBids.sort((a, b) => b.price - a.price);

  const sortedAsks = [...snapshot.asks];
  // Artan sıra: a - b. En düşük satış fiyatı en iyi satıştır.
  sortedAsks.sort((a, b) => a.price - b.price);

  // Sıralamadan SONRA ilk 10'u al; önce kesersek en iyi kademeler kaybolabilir.
  const visibleBids = sortedBids.slice(0, VISIBLE_LEVEL_COUNT);
  const visibleAsks = sortedAsks.slice(0, VISIBLE_LEVEL_COUNT);

  // Görünen bütün kademeler içindeki en büyük adedi bul.
  // İki taraf aynı ölçeği kullansın diye alış ve satışa birlikte bakıyoruz.
  let maxQuantity = 0;
  for (const level of visibleBids) {
    if (level.quantity > maxQuantity) {
      maxQuantity = level.quantity;
    }
  }
  for (const level of visibleAsks) {
    if (level.quantity > maxQuantity) {
      maxQuantity = level.quantity;
    }
  }

  return { bids: visibleBids, asks: visibleAsks, maxQuantity: maxQuantity };
}