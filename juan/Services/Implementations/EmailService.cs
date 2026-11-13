using System.Net;
using System.Net.Mail;
using juan.Services.Email;
using juan.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace juan.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public bool IsConfigured => _settings.IsConfigured;

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            if (!_settings.IsConfigured)
            {
                _logger.LogWarning("Email is not configured. Skipped message to {Email}. Subject: {Subject}", toEmail, subject);
                return false;
            }

            try
            {
                using var mail = new MailMessage
                {
                    From = new MailAddress(_settings.Email, _settings.DisplayName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                mail.To.Add(toEmail);

                using var smtp = new SmtpClient(_settings.Host, _settings.Port)
                {
                    Credentials = new NetworkCredential(_settings.Email, _settings.Password),
                    EnableSsl = true
                };

                await smtp.SendMailAsync(mail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                return false;
            }
        }
    }
}
