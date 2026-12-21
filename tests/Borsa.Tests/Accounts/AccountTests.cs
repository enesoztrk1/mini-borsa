using Borsa.Core.Models;
using Xunit;

namespace Borsa.Tests.Accounts;

public class AccountTests
{
    // [Fact]: "bu bir testtir" işareti
    [Fact]
    public void Constructor_YeniHesap_ParaVeHisselerSifir()
    {
        // Yeni, boş bir hesap oluştur
        var account = new Account();

        // Para sıfır olmalı
        Assert.Equal(0, account.FreeCash);
        Assert.Equal(0, account.ReservedCash);

        // Listelerde tam 5 hisse olmalı
        Assert.Equal(5, account.FreeShares.Count);
        Assert.Equal(5, account.ReservedShares.Count);

        // Her hissenin adedi 0 olmalı
        foreach (var symbol in Account.Symbols)
        {
            Assert.Equal(0, account.FreeShares[symbol]);
            Assert.Equal(0, account.ReservedShares[symbol]);
        }
    }
}