using ERP.Domain.Entities.Email;

namespace ERP.Domain.Interfaces;

public interface IEmailRepository : IRepository<EmailQueue>
{
    Task<IReadOnlyList<EmailQueue>> GetPendingEmailsAsync();
    Task<IReadOnlyList<EmailQueue>> GetByStatusAsync(EmailStatus status);
    Task<EmailQueue?> GetByMessageIdAsync(string messageId);
}
