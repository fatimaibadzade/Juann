namespace juan.Services;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);

    // Kept for existing subscriber and store notification callers.
    Task SendEmailAsync(string toEmail, string subject, string htmlBody);
}
