// Bu bileşen, ekranın üstündeki hisse seçiciyi çizer.
// Hangi hissenin seçili olduğunu KENDİSİ tutmaz; üst bileşenden alır ve
// tıklamayı üst bileşene bildirir. Böylece seçili hisse tek bir yerde durur.

import { SYMBOL_CODES, type SymbolCode } from "../types/market";

interface SymbolSelectorProps {
  // Şu anda seçili olan hisse.
  selectedSymbol: SymbolCode;
  // Kullanıcı bir hisseye tıkladığında çağrılır.
  onSelect: (symbol: SymbolCode) => void;
}

export function SymbolSelector({ selectedSymbol, onSelect }: SymbolSelectorProps) {
  return (
    <div className="flex flex-wrap gap-2" role="group" aria-label="Hisse seçimi">
      {SYMBOL_CODES.map((symbol) => {
        const isSelected = symbol === selectedSymbol;

        // Seçili ve seçili olmayan düğmenin görünümünü ayrı ayrı yazıyoruz.
        // Sınıf adları tam metin olmalı; Tailwind parçalı birleştirilen adları bulamaz.
        let buttonClass = "border-border bg-card text-muted-foreground hover:text-foreground";
        if (isSelected) {
          buttonClass = "border-highlight bg-highlight text-highlight-foreground";
        }

        return (
          <button
            key={symbol}
            type="button"
            // aria-pressed, ekran okuyuculara hangi düğmenin seçili olduğunu söyler.
            aria-pressed={isSelected}
            onClick={() => onSelect(symbol)}
            className={`rounded-md border px-4 py-2 font-mono text-sm font-medium ${buttonClass}`}
          >
            {symbol}
          </button>
        );
      })}
    </div>
  );
}