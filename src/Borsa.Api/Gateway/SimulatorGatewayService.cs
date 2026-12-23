using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Borsa.Api.Gateway;

/// <summary>
/// Simülatöre tek bir WebSocket bağlantısı açar, gelen mesajları dinler ve
/// şimdilik her NEW_ORDER için SYSTEM_BUSY cevabı döner.
/// </summary>
public class SimulatorGatewayService : BackgroundService, IMessageSender
{
    private const string SimulatorWsUrl = "wss://embedlab-o2.ardaongun.com/exchange/ws";
    private const int ReceiveBufferSize = 64 * 1024;

    private readonly ILogger<SimulatorGatewayService> _logger;
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private ClientWebSocket? _webSocket;

    public SimulatorGatewayService(ILogger<SimulatorGatewayService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var apiKey = Environment.GetEnvironmentVariable("LABSIM_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogError("LABSIM_KEY ortam değişkeni tanımlı değil. Simülatör bağlantısı başlatılamadı.");
            return;
        }

        _webSocket = new ClientWebSocket();
        _webSocket.Options.SetRequestHeader("Authorization", $"Bearer {apiKey}");

        try
        {
            _logger.LogInformation("Simülatöre bağlanılıyor: {Url}", SimulatorWsUrl);
            await _webSocket.ConnectAsync(new Uri(SimulatorWsUrl), stoppingToken);
            _logger.LogInformation("Simülatör bağlantısı kuruldu.");

            await ReceiveLoopAsync(_webSocket, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Simülatör bağlantısı kapatılıyor.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Simülatör bağlantısında hata oluştu.");
        }
    }

    private async Task ReceiveLoopAsync(ClientWebSocket socket, CancellationToken stoppingToken)
    {
        var buffer = new byte[ReceiveBufferSize];

        while (socket.State == WebSocketState.Open && !stoppingToken.IsCancellationRequested)
        {
            using var ms = new MemoryStream();
            WebSocketReceiveResult result;

            do
            {
                result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), stoppingToken);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    _logger.LogWarning("Simülatör bağlantıyı kapattı: {Status} {Description}",
                        result.CloseStatus, result.CloseStatusDescription);
                    return;
                }

                ms.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);

            if (result.MessageType != WebSocketMessageType.Text)
            {
                continue;
            }

            var json = Encoding.UTF8.GetString(ms.ToArray());
            await HandleMessageAsync(json, stoppingToken);
        }
    }

    private async Task HandleMessageAsync(string json, CancellationToken stoppingToken)
    {
        Envelope? envelope;
        try
        {
            envelope = JsonSerializer.Deserialize<Envelope>(json);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Geçersiz JSON mesajı yok sayıldı.");
            return;
        }

        if (envelope is null || string.IsNullOrWhiteSpace(envelope.Type))
        {
            return;
        }

        if (envelope.Type == "NEW_ORDER")
        {
            var order = envelope.Payload.Deserialize<NewOrderPayload>();
            if (order is null)
            {
                return;
            }

            _logger.LogInformation(
                "Gelen Emir -> Hesap: {AccountId}, ClientOrderId: {ClientOrderId}, Hisse: {Symbol}, Yön: {Side}, Tip: {Type}, Fiyat: {Price}, Adet: {Quantity}",
                envelope.AccountId, order.ClientOrderId, order.Symbol, order.Side, order.Type, order.Price, order.Quantity);

            var rejectPayload = new OrderRejectPayload
            {
                ClientOrderId = order.ClientOrderId,
                Reason = "SYSTEM_BUSY"
            };

            var response = new Envelope
            {
                Type = "ORDER_REJECT",
                MessageId = Guid.NewGuid().ToString(),
                AccountId = envelope.AccountId,
                Payload = JsonSerializer.SerializeToElement(rejectPayload)
            };

            await SendAsync(response, stoppingToken);
        }
        else
        {
            _logger.LogInformation("Diğer mesaj alındı: {Type}", envelope.Type);
        }
    }

    public async Task SendAsync(Envelope message, CancellationToken cancellationToken = default)
    {
        if (_webSocket is null || _webSocket.State != WebSocketState.Open)
        {
            return;
        }

        var json = JsonSerializer.Serialize(message);
        var bytes = Encoding.UTF8.GetBytes(json);

        await _sendLock.WaitAsync(cancellationToken);
        try
        {
            await _webSocket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                endOfMessage: true,
                cancellationToken);
        }
        finally
        {
            _sendLock.Release();
        }
    }
}
