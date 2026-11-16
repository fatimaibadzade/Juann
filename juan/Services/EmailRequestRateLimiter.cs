using juan.Services;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;
using System.Text;

namespace juan.Services;

public sealed class EmailRequestRateLimiter(IMemoryCache cache) : IEmailRequestRateLimiter
{
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
    private const int EmailLimit = 5;
    private const int IpLimit = 30;
    private readonly object _gate = new();

    public bool TryAcquire(string? ipAddress, string normalizedEmail)
    {
        var ipKey = MakeKey("ip", string.IsNullOrWhiteSpace(ipAddress) ? "unknown" : ipAddress);
        var emailKey = MakeKey("email", normalizedEmail);

        lock (_gate)
        {
            var ipCount = cache.Get<int?>(ipKey) ?? 0;
            var emailCount = cache.Get<int?>(emailKey) ?? 0;
            if (ipCount >= IpLimit || emailCount >= EmailLimit)
            {
                return false;
            }

            var options = new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = Window };
            cache.Set(ipKey, ipCount + 1, options);
            cache.Set(emailKey, emailCount + 1, options);
            return true;
        }
    }

    private static string MakeKey(string kind, string value)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
        return $"account-email-limit:{kind}:{hash}";
    }
}
