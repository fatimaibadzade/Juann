using juan.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace juan.Services;

public sealed class AccountEmailSender(
    AccountEmailQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<AccountEmailSender> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var email in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                await emailService.SendAsync(email.To, email.Subject, email.HtmlBody);
            }
            catch
            {
                // Do not log recipient addresses, message bodies, tokens, or SMTP exception details.
                logger.LogWarning("An account email could not be delivered. The recipient can request a new link.");
            }
        }
    }
}
