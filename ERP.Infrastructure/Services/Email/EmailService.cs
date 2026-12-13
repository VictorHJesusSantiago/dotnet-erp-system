using System.Net;
using System.Net.Mail;
using ERP.Application.Interfaces;
using ERP.Application.DTOs.Email;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ERP.Infrastructure.Services.Email;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = CreateSmtpClient();
            using var mailMessage = CreateMailMessage(message);
            await client.SendMailAsync(mailMessage, cancellationToken);
            _logger.LogInformation("Email sent to {To}", message.To);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To}", message.To);
            throw;
        }
    }

    public async Task SendBulkAsync(IEnumerable<EmailMessage> messages, CancellationToken cancellationToken = default)
    {
        using var client = CreateSmtpClient();
        foreach (var message in messages)
        {
            try
            {
                using var mailMessage = CreateMailMessage(message);
                await client.SendMailAsync(mailMessage, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send bulk email to {To}", message.To);
            }
        }
    }

    public async Task<string> SendTemplatedAsync(string templateName, string to, Dictionary<string, string> parameters, CancellationToken cancellationToken = default)
    {
        var body = await RenderTemplateAsync(templateName, parameters, cancellationToken);
        var message = new EmailMessage
        {
            To = to,
            Subject = parameters.GetValueOrDefault("Subject", "No Subject"),
            Body = body,
            IsHtml = true
        };
        await SendAsync(message, cancellationToken);
        return "sent";
    }

    public Task<string> GetTemplateAsync(string templateName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(templateName)
            || Path.IsPathRooted(templateName)
            || templateName.IndexOfAny(new[] { '/', '\\' }) >= 0
            || templateName is "." or "..")
            throw new ArgumentException("A single email template name is required.", nameof(templateName));

        var templateRoot = Path.GetFullPath(_settings.TemplatePath);
        var templatePath = Path.GetFullPath($"{templateName}.html", templateRoot);
        var relativePath = Path.GetRelativePath(templateRoot, templatePath);
        if (Path.IsPathRooted(relativePath)
            || relativePath == ".."
            || relativePath.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            || relativePath.StartsWith($"..{Path.AltDirectorySeparatorChar}", StringComparison.Ordinal))
            throw new UnauthorizedAccessException("The requested template is outside the configured template directory.");

        if (!File.Exists(templatePath))
            throw new FileNotFoundException($"Email template '{templateName}' not found");

        return File.ReadAllTextAsync(templatePath, cancellationToken);
    }

    private SmtpClient CreateSmtpClient()
    {
        return new SmtpClient(_settings.SmtpServer, _settings.Port)
        {
            Credentials = new NetworkCredential(_settings.Username, _settings.Password),
            EnableSsl = _settings.UseSsl
        };
    }

    private static MailMessage CreateMailMessage(EmailMessage message)
    {
        var mailMessage = new MailMessage
        {
            From = new MailAddress(message.From ?? "noreply@erp.com"),
            Subject = message.Subject,
            Body = message.Body,
            IsBodyHtml = message.IsHtml
        };

        mailMessage.To.Add(message.To);

        if (!string.IsNullOrEmpty(message.Cc))
            mailMessage.CC.Add(message.Cc);

        if (!string.IsNullOrEmpty(message.Bcc))
            mailMessage.Bcc.Add(message.Bcc);

        if (message.Attachments != null)
        {
            foreach (var attachment in message.Attachments)
            {
                mailMessage.Attachments.Add(new Attachment(attachment.Content, attachment.FileName, attachment.ContentType));
            }
        }

        return mailMessage;
    }

    private async Task<string> RenderTemplateAsync(string templateName, Dictionary<string, string> parameters, CancellationToken cancellationToken)
    {
        var template = await GetTemplateAsync(templateName, cancellationToken);
        foreach (var param in parameters)
        {
            template = template.Replace($"{{{{{param.Key}}}}}", WebUtility.HtmlEncode(param.Value));
        }
        return template;
    }
}

public class EmailSettings
{
    public string SmtpServer { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = true;
    public string TemplatePath { get; set; } = "Templates/Email";
    public string DefaultFrom { get; set; } = "noreply@erp.com";
}
