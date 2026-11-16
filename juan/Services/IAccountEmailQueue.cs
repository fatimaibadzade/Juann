namespace juan.Services;

public interface IAccountEmailQueue
{
    bool TryQueue(string to, string subject, string htmlBody);
}

public sealed record QueuedEmail(string To, string Subject, string HtmlBody);
