namespace Borsa.Core.Models;

// Yön düz yazı olsaydı "Buy", "buy", "alış" gibi farklı yazımlar karışırdı.
// enum, bu iki seçenek dışında bir isim yazılmasını engeller.
public enum Side
{
    Buy,
    Sell
}