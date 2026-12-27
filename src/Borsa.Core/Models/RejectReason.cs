namespace Borsa.Core.Models;

// Emrin neden reddedildiği (PRD Ek 1)
public enum RejectReason
{
    InvalidOrder,           // alanlar hatalı
    UnknownSymbol,          // böyle bir hisse yok
    DuplicateClientOrderId, // aynı emir tekrar geldi
    InsufficientFunds,      // para yetmiyor
    InsufficientShares,     // hisse yetmiyor
    SystemBusy              // sistem aşırı yüklü
}