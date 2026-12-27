// Bu dosya, sayıları ekranda gösterilecek METNE çeviren fonksiyonları içerir.
// Kuruştan TL'ye çevirme yalnızca burada yapılır. Uygulamanın geri kalanı
// (veri kaynağı, sıralama, spread hesabı) hep kuruş tam sayısıyla çalışır.

// Türkçe sayı biçimi: binlik ayracı nokta, ondalık ayracı virgül, hep 2 ondalık hane.
// Biçimleyiciyi bir kez oluşturup tekrar kullanıyoruz; her çağrıda yeniden kurmak gereksiz.
const priceFormatter = new Intl.NumberFormat("tr-TR", {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

// Adetler tam sayıdır; yalnızca binlik ayracı eklenir (ör. 12.450).
const quantityFormatter = new Intl.NumberFormat("tr-TR");

// Kuruş cinsinden fiyatı TL metnine çevirir. Ör. 28550 -> "285,50".
export function formatPrice(priceInKurus: number): string {
  const priceInLira = priceInKurus / 100;
  return priceFormatter.format(priceInLira);
}

// Adedi binlik ayraçlı metne çevirir. Ör. 12450 -> "12.450".
export function formatQuantity(quantity: number): string {
  return quantityFormatter.format(quantity);
}