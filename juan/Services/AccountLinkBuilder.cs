using System.Net;

namespace juan.Services;

public sealed class AccountLinkBuilder(IConfiguration configuration, IWebHostEnvironment environment)
{
    public string Build(string relativePath)
    {
        var configuredBaseUrl = configuration["AppSettings:BaseUrl"]?.Trim();
        if (!Uri.TryCreate(configuredBaseUrl, UriKind.Absolute, out var baseUri) ||
            (baseUri.Scheme != Uri.UriSchemeHttps && !IsDevelopmentLoopback(baseUri)) ||
            !string.IsNullOrEmpty(baseUri.UserInfo) ||
            !string.IsNullOrEmpty(baseUri.Query) ||
            !string.IsNullOrEmpty(baseUri.Fragment))
        {
            throw new InvalidOperationException("AppSettings:BaseUrl must be an absolute HTTPS URL (localhost is allowed in Development).");
        }

        var normalizedBase = new Uri(baseUri.AbsoluteUri.TrimEnd('/') + "/", UriKind.Absolute);
        return new Uri(normalizedBase, relativePath.TrimStart('/')).AbsoluteUri;
    }

    private bool IsDevelopmentLoopback(Uri uri)
    {
        if (!environment.IsDevelopment() || uri.Scheme != Uri.UriSchemeHttp)
        {
            return false;
        }

        return string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase) ||
            IPAddress.TryParse(uri.Host, out var address) && IPAddress.IsLoopback(address);
    }
}
