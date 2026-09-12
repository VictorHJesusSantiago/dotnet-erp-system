namespace ERP.Infrastructure.Services.Email;

public interface IEmailSettings
{
    string SmtpServer { get; }
    int Port { get; }
    string Username { get; }
    string Password { get; }
    bool UseSsl { get; }
    string TemplatePath { get; }
    string DefaultFrom { get; }
}
