import { useEffect, useState } from "react";
import OrderBook from "./OrderBook";
import { mockSnapshot } from "./mockData";
import type { BookSnapshot } from "./types";

function App() {
  const [snapshot, setSnapshot] = useState<BookSnapshot>(mockSnapshot);

  useEffect(() => {
    const timer = setInterval(() => {
      setSnapshot((old) => ({
        ...old,
        sequence: old.sequence + 1,
        bids: old.bids.map((level) => ({
          ...level,
          quantity: Math.max(
            1,
            level.quantity + Math.floor(Math.random() * 101) - 50
          ),
        })),
      }));
    }, 1000);

    return () => clearInterval(timer);
  }, []);

  return (
    <div>
      <h1>Borsa Paneli</h1>
      <OrderBook snapshot={snapshot} />
    </div>
  );
}

export default App;