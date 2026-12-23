namespace Borsa.Core.Models;

// Limit emrin fiyat sınırı vardır, Market emrin yoktur.
// Motor ikisine farklı davranacağı için türü ayrıca tutuyoruz.
public enum OrderType
{
    Limit,
    Market
}