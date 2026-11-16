using juan.Services;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Mail;

namespace juan.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public Task SendEmailAsync(string toEmail, string subject, string htmlBody) =>
        SendAsync(toEmail, subject, htmlBody);

    public async Task SendAsync(string to, string subject, string body)
    {
        var secureSocketOptions = GetSecureSocketOptions();
        var from = ValidateAndParseFrom();
        if (string.IsNullOrWhiteSpace(to) || string.IsNullOrWhiteSpace(subject))
        {
            throw new EmailDeliveryException("Email recipient and subject are required.");
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(from);
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = body ?? string.Empty }.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();
            await client.ConnectAsync(_settings.Host.Trim(), _settings.Port, secureSocketOptions);

            var username = _settings.Username.Trim();
            var password = _settings.Password;
            if (!string.IsNullOrEmpty(username) || !string.IsNullOrEmpty(password))
            {
                if (string.IsNullOrWhiteSpace(username))
                {
                    username = from.Address;
                }

                if (string.IsNullOrEmpty(password))
                {
                    throw new EmailDeliveryException("SMTP password is missing.");
                }

                await client.AuthenticateAsync(username, password);
            }

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (EmailDeliveryException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new EmailDeliveryException("Email delivery failed.", ex);
        }
    }

    private SecureSocketOptions GetSecureSocketOptions()
    {
        if (string.IsNullOrWhiteSpace(_settings.Host) || _settings.Port is < 1 or > 65535)
        {
            throw new EmailDeliveryException("SMTP host and valid port are required.");
        }

        var mode = _settings.TlsMode.Trim();
        if (string.IsNullOrEmpty(mode))
        {
            mode = _settings.Port switch
            {
                587 => "StartTls",
                465 => "SslOnConnect",
                _ => string.Empty
            };
        }

        return mode.ToLowerInvariant() switch
        {
            "starttls" when _settings.Port == 587 => SecureSocketOptions.StartTls,
            "sslonconnect" when _settings.Port == 465 => SecureSocketOptions.SslOnConnect,
            _ => throw new EmailDeliveryException("SMTP TLS mode must be StartTls on port 587 or SslOnConnect on port 465.")
        };
    }

    private MailboxAddress ValidateAndParseFrom()
    {
        if (string.IsNullOrWhiteSpace(_settings.From) ||
            !MailboxAddress.TryParse(_settings.From, out var from) ||
            string.IsNullOrWhiteSpace(from.Address))
        {
            throw new EmailDeliveryException("A valid SMTP From address is required.");
        }

        return new MailboxAddress(_settings.FromName?.Trim() ?? string.Empty, from.Address);
    }
}
