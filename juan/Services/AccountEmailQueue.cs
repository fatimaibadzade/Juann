using juan.Services;
using System.Threading.Channels;

namespace juan.Services;

public sealed class AccountEmailQueue : IAccountEmailQueue
{
    private readonly Channel<QueuedEmail> _channel = Channel.CreateBounded<QueuedEmail>(
        new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        });

    public bool TryQueue(string to, string subject, string htmlBody) =>
        _channel.Writer.TryWrite(new QueuedEmail(to, subject, htmlBody));

    public IAsyncEnumerable<QueuedEmail> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}
