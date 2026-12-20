import type { BookSnapshot } from "./types";
function formatPrice(kurus: number): string {
  return (kurus / 100).toFixed(2);//virgulden sonra hem iki basamak goster
}

type OrderBookProps = {
  snapshot: BookSnapshot;
};//mock dosyasinda yaptigimiz gibi

function OrderBook({ snapshot }: OrderBookProps) {
  return (
  <div>
      <h2>Emir Defteri: {snapshot.symbol}</h2>
      <div style={{ display: "flex", gap: "2rem" }}>
        <div>
          <h3>Alıs</h3>
          <table>
            <thead>
              <tr>
                <th>Fiyat</th>
                <th>Adet</th>
              </tr>
            </thead>
            <tbody>
                {snapshot.bids.slice(0, 10).map((level) =>  (
                <tr key={level.price}>
                  <td style={{ color: "green" }}>{formatPrice(level.price)}</td>
                  <td>{level.quantity}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <div>
          <h3>Satıs</h3>
          <table>
            <thead>
              <tr>
                <th>Fiyat</th>
                <th>Adet</th>
              </tr>
            </thead>
            <tbody>
                 {snapshot.asks.slice(0, 10).map((level) => (
                <tr key={level.price}>
                  <td style={{ color: "red" }}>{formatPrice(level.price)}</td>
                  <td>{level.quantity}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}

export default OrderBook;