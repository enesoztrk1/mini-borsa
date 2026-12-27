// Bu bileşen, emir defteri ekranının tamamıdır ve ekrandaki tek "durum" (state) sahibidir.
// Görevi: seçili hisseyi tutmak, veri kaynağına abone olmak ve gelen veriyi
// alt bileşenlere dağıtmak. Çizim işini alt bileşenler yapar.

import { useEffect, useState } from "react";

import { BookSide } from "./BookSide";
import { BookSummary } from "./BookSummary";
import { SymbolSelector } from "./SymbolSelector";
import type { MarketDataSource } from "../data/MarketDataSource";
import { prepareOrderBook } from "../orderBook/prepareOrderBook";
import type { BookSnapshot, SymbolCode } from "../types/market";

interface OrderBookScreenProps {
  // Verinin geleceği kaynak. Tipi ARAYÜZDÜR; bu bileşen kaynağın sahte mi
  // gerçek mi olduğunu bilmez ve bilmesine gerek yoktur.
  dataSource: MarketDataSource;
}

export function OrderBookScreen({ dataSource }: OrderBookScreenProps) {
  // Seçili hisse. Varsayılan IZMT.
  const [selectedSymbol, setSelectedSymbol] = useState<SymbolCode>("IZMT");
  // Kaynaktan gelen son görüntü. Henüz veri gelmediyse null.
  const [snapshot, setSnapshot] = useState<BookSnapshot | null>(null);

  // Bu etki, selectedSymbol her değiştiğinde yeniden çalışır.
  useEffect(() => {
    // Önce eski hissenin verisini temizle; yeni hissenin başlığı altında
    // bir an bile eski hissenin fiyatları görünmesin.
    setSnapshot(null);

    // Yeni hisseye abone ol. Her yeni görüntü setSnapshot ile state'e yazılır,
    // state değişince React ekranı yeniden çizer.
    const unsubscribe = dataSource.subscribe(selectedSymbol, setSnapshot);

    // React bu fonksiyonu iki durumda çağırır: hisse değişmeden hemen önce ve
    // ekran kapanırken. Böylece eski abonelik her zaman kapatılır.
    return unsubscribe;
  }, [dataSource, selectedSymbol]);

  // Sıralama ve 10 kademe sınırı burada, tek fonksiyonda uygulanır.
  // useMemo kullanmıyoruz: en fazla 30 kademeyi sıralamak çok hızlıdır ve
  // snapshot zaten her 200 ms'de değiştiği için önbelleğin bir faydası olmaz.
  const view = prepareOrderBook(snapshot);

  return (
    <main className="mx-auto flex min-h-screen max-w-3xl flex-col gap-4 px-4 py-8">
      <header className="flex flex-col gap-3">
        <h1 className="text-lg font-semibold">
          Emir Defteri <span className="font-mono text-highlight">{selectedSymbol}</span>
        </h1>
        <SymbolSelector selectedSymbol={selectedSymbol} onSelect={setSelectedSymbol} />
      </header>

      <BookSummary view={view} />

      <div className="grid grid-cols-2 gap-3">
        <BookSide title="Alış" side="bid" levels={view.bids} maxQuantity={view.maxQuantity} />
        <BookSide title="Satış" side="ask" levels={view.asks} maxQuantity={view.maxQuantity} />
      </div>
    </main>
  );
}