using Borsa.Api.Gateway;
using Borsa.Api.MarketData;                                       // Yeni EKLENDİ


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SimulatorGatewayService>();
builder.Services.AddSingleton<IMessageSender>(sp => sp.GetRequiredService<SimulatorGatewayService>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<SimulatorGatewayService>());
// SignalR altyapısını açar
builder.Services.AddSignalR();                                    // EKLENDİ
// Sahte defter kaynağı, tek kopya
builder.Services.AddSingleton<DemoBookSource>();                  // EKLENDİ
// Arayüzü isteyene MarketDataPublisher verilir
builder.Services.AddSingleton<IMarketDataPublisher, MarketDataPublisher>(); // EKLENDİ
// 100 ms'lik yayın servisini başlatır
builder.Services.AddHostedService<BookBroadcaster>();             // EKLENDİ

var app = builder.Build();

app.MapGet("/", () => "Mini Borsa API çalışıyor.");
app.MapHub<MarketDataHub>("/hubs/market");                        // EKLENDİ


app.Run();
