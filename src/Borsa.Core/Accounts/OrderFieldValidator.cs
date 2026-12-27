using Borsa.Core.Models;

namespace Borsa.Core.Accounts;

public static class OrderFieldValidator
{
    // Sınırlar PRD Ek 1'den
    private const long MinPrice = 1;
    private const long MaxPrice = 100_000_000;
    private const long MinQuantity = 1;
    private const long MaxQuantity = 1_000_000;
    private const int MaxClientOrderIdLength = 64;

    // null dönerse emir bu kontrollerden geçti demek
    public static RejectReason? Validate(Order order)
    {
        // Sıra önemli: önce alanlar, sonra hisse (PRD Ek 2 §1)
        if (string.IsNullOrEmpty(order.AccountId) ||
            string.IsNullOrEmpty(order.ClientOrderId) ||
            order.ClientOrderId.Length > MaxClientOrderIdLength ||
            string.IsNullOrEmpty(order.Symbol))
            return RejectReason.InvalidOrder;

        if (order.Quantity < MinQuantity || order.Quantity > MaxQuantity)
            return RejectReason.InvalidOrder;

        if (!IsPriceValid(order))
            return RejectReason.InvalidOrder;

        if (!Account.Symbols.Contains(order.Symbol))
            return RejectReason.UnknownSymbol;

        return null;
    }

    private static bool IsPriceValid(Order order)
    {
        // MARKET emirde fiyat hiç olmamalı
        if (order.Type == OrderType.Market)
            return order.Price is null;

        // LIMIT emirde fiyat olmalı ve sınır içinde (null ise false döner)
        return order.Price is >= MinPrice and <= MaxPrice;
    }
}