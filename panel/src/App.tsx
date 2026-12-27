// Emir defteri ekranını içeri alıyoruz
import { OrderBookScreen } from "./components/OrderBookScreen";
// Kullanılacak veri kaynağı (şimdilik sahte veri)
import { currentDataSource } from "./data/currentDataSource";

// Uygulamanın ana bileşeni
function App() {
  return <OrderBookScreen dataSource={currentDataSource} />;
}

// main.tsx kullanabilsin diye dışarı açıyoruz
export default App;