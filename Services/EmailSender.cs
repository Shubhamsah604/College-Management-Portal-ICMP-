using Microsoft.AspNetCore.Identity.UI.Services;

namespace ISMTCollegePortal.Services;

public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        _logger.LogInformation("Email to {Email} — Subject: {Subject}\n{Body}", email, subject, htmlMessage);
        return Task.CompletedTask;
    }
}
