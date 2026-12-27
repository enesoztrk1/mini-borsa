using System.Globalization;
using Borsa.Core.Models;

namespace Borsa.Core.Accounts;

public static class AccountCsvReader
{
    private const string Header = "accountId,apiKey,cash,KRFZ,IZMT,GBZE,DRCE,KRMS";
    private const int ColumnCount = 8;
    private const int FirstShareColumn = 3; // hisseler 3. sütundan başlar

    // Satırları alır, "hesap kimliği -> hesap" sözlüğü döndürür
    public static Dictionary<string, Account> Read(IEnumerable<string> lines)
    {
        var accounts = new Dictionary<string, Account>();
        var headerRead = false;

        foreach (var line in lines)
        {
            // İlk satır başlık: hesap değil, sadece kontrol edilir
            if (!headerRead)
            {
                if (line != Header)
                    throw new FormatException("accounts.csv başlık satırı hatalı");

                headerRead = true;
                continue; // sonraki satıra geç
            }

            var account = ParseLine(line);
            accounts.Add(account.AccountId, account); // aynı id iki kez gelirse hata verir
        }

        if (!headerRead)
            throw new FormatException("accounts.csv boş");

        return accounts;
    }

    // Tek satırı tek hesaba çevirir
    private static Account ParseLine(string line)
    {
        var columns = line.Split(','); // virgüllerden böl

        if (columns.Length != ColumnCount)
            throw new FormatException("accounts.csv satırında sütun sayısı hatalı");

        // columns[1] apiKey: kullanılmıyor
        var account = new Account
        {
            AccountId = columns[0],
            FreeCash = ParseNumber(columns[2])
        };

        // i = 0 ise KRFZ, 3. sütunda; i = 1 ise IZMT, 4. sütunda...
        for (int i = 0; i < Account.Symbols.Count; i++)
        {
            account.FreeShares[Account.Symbols[i]] = ParseNumber(columns[FirstShareColumn + i]);
        }

        return account;
    }

    // Metni sayıya çevirir; sadece rakam kabul eder (eksi sayı olmaz)
    private static long ParseNumber(string text) =>
        long.Parse(text, NumberStyles.None, CultureInfo.InvariantCulture);
}