// Bu dosya, sistemde işlem gören hisse kodlarının tek listesini tutar.
namespace Borsa.Api.MarketData;

// static: bu sınıftan nesne üretilmez, listeye doğrudan MarketSymbols.All diye ulaşılır.
public static class MarketSymbols
{
    // Paneldeki SymbolCode tipiyle aynı beş kod. Liste değişirse iki tarafta da güncellenmeli.
    public static readonly string[] All = { "KRFZ", "IZMT", "GBZE", "DRCE", "KRMS" };

    // Verilen kod listede var mı? Hub, istemciden gelen kodu bununla doğrular.
    public static bool IsValid(string? symbol)
    {
        // null gelirse geçersiz say; değilse listede ara.
        return symbol != null && All.Contains(symbol);
    }
}