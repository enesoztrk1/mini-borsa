# Mini Borsa

Beş hisselik (`KRFZ`, `IZMT`, `GBZE`, `DRCE`, `KRMS`) bir borsa için emir eşleştirme motoru ve canlı izleme paneli.

## Gereksinimler

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Node.js (panel geliştirme için)

## Derleme ve Test

```bash
dotnet build
dotnet test
```

## Klasör Yapısı

```text
mini-borsa/
├── src/
│   ├── Borsa.Core/        # Saf C#: ortak modeller, emir defteri (Matching), hesaplar (Accounts)
│   ├── Borsa.Api/         # ASP.NET Core: simülatör bağlantısı (Gateway), uç noktalar (Endpoints), piyasa verisi (MarketData)
│   └── Borsa.Storage/     # Olay kaydı ve çöküşten geri yükleme
├── tests/
│   └── Borsa.Tests/       # Birim testleri (Matching/, Accounts/, Gateway/, Storage/)
├── panel/                 # React + TypeScript canlı borsa paneli
├── docs/
│   └── adr/               # Mimari karar kayıtları (ADR)
├── .github/               # CI ve PR şablonları
└── MiniBorsa.sln
```
