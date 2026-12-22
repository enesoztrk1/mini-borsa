namespace Borsa.Core.Models;

public class Order
{
    // Kimlik: bizim sistemin verdiği ve botun verdiği numara
    public string OrderId { get; set; } = "";
    public string ClientOrderId { get; set; } = "";

    // Kim, hangi hisse, hangi yön, hangi tür
    public string AccountId { get; set; } = "";
    public string Symbol { get; set; } = "";
    public Side Side { get; set; }
    public OrderType Type { get; set; }

    // Kuruş cinsinden. Market emrin fiyatı olmadığı için boş (null) olabilir.
    public long? Price { get; set; }

    // Quantity ilk istenen miktardır; satış oldukça yalnızca RemainingQuantity azalır.
    public long Quantity { get; set; }
    public long RemainingQuantity { get; set; }

    // Aynı fiyatta kimin önce geldiğini bununla anlarız.
    public long Sequence { get; set; }
}