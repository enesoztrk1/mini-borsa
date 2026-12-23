namespace Borsa.Api.Gateway;

/// <summary>
/// Simülatöre WebSocket üzerinden mesaj gönderen arayüz.
/// </summary>
public interface IMessageSender
{
    Task SendAsync(Envelope message, CancellationToken cancellationToken = default);
}
