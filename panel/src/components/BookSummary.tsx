// Bu bileşen, defterin üstündeki özeti çizer: en iyi alış, en iyi satış ve spread.
// Spread = en iyi satış - en iyi alış. Alıcı ile satıcı arasındaki fiyat farkıdır.

import { formatPrice } from "../orderBook/formatters";
import type { OrderBookView } from "../orderBook/prepareOrderBook";

interface BookSummaryProps {
  // prepareOrderBook'un ürettiği, sıralanmış hazır veri.
  view: OrderBookView;
}

export function BookSummary({ view }: BookSummaryProps) {
  // Diziler sıralı geldiği için ilk eleman en iyi kademedir.
  // Veri henüz gelmediyse dizi boştur ve bu değerler undefined olur.
  const bestBid = view.bids[0];
  const bestAsk = view.asks[0];

  // Veri yokken gösterilecek yer tutucu. Kutular boş kalıp yer değiştirmesin diye var.
  let bestBidText = "—";
  let bestAskText = "—";
  let spreadText = "—";

  if (bestBid !== undefined) {
    bestBidText = formatPrice(bestBid.price);
  }
  if (bestAsk !== undefined) {
    bestAskText = formatPrice(bestAsk.price);
  }
  if (bestBid !== undefined && bestAsk !== undefined) {
    // Çıkarmayı kuruş (tam sayı) üzerinde yapıyoruz, TL'ye en son çeviriyoruz.
    // Böylece ondalık yuvarlama hatası oluşmaz.
    spreadText = formatPrice(bestAsk.price - bestBid.price);
  }

  return (
    <dl className="grid grid-cols-3 gap-3">
      <div className="rounded-md border border-border bg-card px-4 py-3">
        <dt className="text-xs text-muted-foreground">En İyi Alış</dt>
        <dd className="font-mono text-xl font-medium tabular-nums text-bid">{bestBidText}</dd>
      </div>
      <div className="rounded-md border border-border bg-card px-4 py-3">
        <dt className="text-xs text-muted-foreground">En İyi Satış</dt>
        <dd className="font-mono text-xl font-medium tabular-nums text-ask">{bestAskText}</dd>
      </div>
      <div className="rounded-md border border-border bg-card px-4 py-3">
        <dt className="text-xs text-muted-foreground">Spread</dt>
        <dd className="font-mono text-xl font-medium tabular-nums">{spreadText}</dd>
      </div>
    </dl>
  );
}