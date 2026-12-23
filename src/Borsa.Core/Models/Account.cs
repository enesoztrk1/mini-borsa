namespace Borsa.Core.Models;

public class Account
{
    // Borsadaki 5 hisse. static: her hesap için ayrı değil, tek liste
    public static readonly IReadOnlyList<string> Symbols =
        new[] { "KRFZ", "IZMT", "GBZE", "DRCE", "KRMS" };

    // Hesabın kimliği. Boş metinle başlar ki null olmasın
    public string AccountId { get; set; } = string.Empty;

    // Para kuruş cinsinden long; double yuvarlama hatası yapar
    public long FreeCash { get; set; }       // harcayabileceği para
    public long ReservedCash { get; set; }   // bekleyen alış emrine ayrılan para

    // Hisse adı -> adet
    public Dictionary<string, long> FreeShares { get; set; } = CreateEmptyShares();
    public Dictionary<string, long> ReservedShares { get; set; } = CreateEmptyShares();

    // 5 hissenin hepsi 0 adetle başlasın
    private static Dictionary<string, long> CreateEmptyShares()
    {
        var shares = new Dictionary<string, long>();

        foreach (var symbol in Symbols)
        {
            shares[symbol] = 0;
        }

        return shares;
    }
}