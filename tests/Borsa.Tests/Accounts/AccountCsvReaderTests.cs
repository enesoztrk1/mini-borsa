using Borsa.Core.Accounts;
using Xunit;

namespace Borsa.Tests.Accounts;

public class AccountCsvReaderTests
{
    private const string Header = "accountId,apiKey,cash,KRFZ,IZMT,GBZE,DRCE,KRMS";

    // Örnek satır; apiKey uydurma
    private const string Row =
        "ACC-0001,00000000000000000000000000000000,85000000,12000,4500,3000,8000,1500";

    // 1) Doğru dosya doğru okunuyor mu?
    [Fact]
    public void Read_GecerliSatir_HesabiDogruOkur()
    {
        var accounts = AccountCsvReader.Read(new[] { Header, Row });

        var account = accounts["ACC-0001"];
        Assert.Equal(85000000, account.FreeCash);
        Assert.Equal(12000, account.FreeShares["KRFZ"]); // ilk hisse
        Assert.Equal(1500, account.FreeShares["KRMS"]);  // son hisse
    }

    // 2) Başlık yanlışsa hata vermeli
    [Fact]
    public void Read_YanlisBaslik_HataVerir()
    {
        Assert.Throws<FormatException>(
            () => AccountCsvReader.Read(new[] { "yanlis", Row }));
    }

    // 3) Aynı hesap iki kez gelirse hata vermeli
    [Fact]
    public void Read_AyniHesapIkiKez_HataVerir()
    {
        Assert.Throws<ArgumentException>(
            () => AccountCsvReader.Read(new[] { Header, Row, Row }));
    }
}