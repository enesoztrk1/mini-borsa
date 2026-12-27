// Bu bileşen, emir defterinin TEK bir tarafını (Alış ya da Satış) tablo olarak çizer.
// Sıralama yapmaz; kademeleri verildiği sırayla gösterir.
// Her zaman 10 satır çizer ki veri azalsa ya da gecikse bile ekran zıplamasın.

import { formatPrice, formatQuantity } from "../orderBook/formatters";
import { VISIBLE_LEVEL_COUNT } from "../orderBook/prepareOrderBook";
import type { PriceLevel } from "../types/market";

interface BookSideProps {
  // Sütun başlığı: "Alış" ya da "Satış".
  title: string;
  // Hangi taraf olduğu. Rengi (yeşil/kırmızı) buna göre seçiyoruz.
  side: "bid" | "ask";
  // Gösterilecek kademeler (zaten sıralı ve en fazla 10 tane).
  levels: PriceLevel[];
  // Derinlik çubuğunun %100 sayılacağı adet.
  maxQuantity: number;
}

export function BookSide({ title, side, levels, maxQuantity }: BookSideProps) {
  // Alış yeşil, satış kırmızı. Sınıf adlarını tam metin olarak yazıyoruz.
  let priceClass = "text-ask";
  let barClass = "bg-ask-bar";
  if (side === "bid") {
    priceClass = "text-bid";
    barClass = "bg-bid-bar";
  }

  // Satırları bir döngüyle hazırlıyoruz. Döngü kademe sayısına göre değil,
  // sabit 10'a göre döner; eksik kademelerin yerine "—" yazılır.
  const rows = [];
  for (let index = 0; index < VISIBLE_LEVEL_COUNT; index++) {
    const level = levels[index];
    let priceText = "—";
    let quantityText = "—";
    let barWidthPercent = 0;

    if (level !== undefined) {
      priceText = formatPrice(level.price);
      quantityText = formatQuantity(level.quantity);
      // Çubuğun genişliği: bu kademenin adedi / en büyük adet. Sıfıra bölmeyi engelliyoruz.
      if (maxQuantity > 0) {
        barWidthPercent = (level.quantity / maxQuantity) * 100;
      }
    }

    rows.push(
      // key olarak fiyatı değil satır sırasını kullanıyoruz. Fiyat değişince React satırı
      // silip yeniden oluşturmaz, yalnızca içindeki metni günceller; satırlar yerinde kalır.
      <li key={index} className="relative flex h-8 items-center justify-between px-3">
        {/* Derinlik çubuğu: rakamların ARKASINDA durur, sağdan sola doğru uzar. */}
        <div
          className={`absolute inset-y-0.5 right-0 rounded-sm ${barClass}`}
          style={{ width: `${barWidthPercent}%` }}
        />
        {/* relative, rakamların çubuğun önünde görünmesini sağlar. */}
        <span className={`relative ${priceClass}`}>{priceText}</span>
        <span className="relative">{quantityText}</span>
      </li>,
    );
  }

  return (
    <section className="rounded-md border border-border bg-card" aria-label={title}>
      <h2 className={`border-b border-border px-3 py-2 text-sm font-semibold ${priceClass}`}>
        {title}
      </h2>
      <div className="flex justify-between px-3 py-2 text-xs text-muted-foreground">
        <span>Fiyat (TL)</span>
        <span>Toplam Adet</span>
      </div>
      {/* tabular-nums: her rakam aynı genişlikte çizilir, sayılar değişirken titremez. */}
      <ol className="pb-1 font-mono text-sm tabular-nums">{rows}</ol>
    </section>
  );
}