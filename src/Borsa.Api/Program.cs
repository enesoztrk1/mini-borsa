using Borsa.Api.Gateway;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SimulatorGatewayService>();
builder.Services.AddSingleton<IMessageSender>(sp => sp.GetRequiredService<SimulatorGatewayService>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<SimulatorGatewayService>());

var app = builder.Build();

app.MapGet("/", () => "Mini Borsa API çalışıyor.");

app.Run();
