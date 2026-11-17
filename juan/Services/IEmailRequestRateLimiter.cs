namespace juan.Services;

public interface IEmailRequestRateLimiter
{
    bool TryAcquire(string? ipAddress, string normalizedEmail);
}
