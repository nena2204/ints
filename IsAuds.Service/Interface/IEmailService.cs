using IsAuds.Domain.Dto.Email;

namespace IsAuds.Service.Interface;

public interface IEmailService
{
    Task SendEmailAsync(EmailMessage message, CancellationToken cancellationToken = default);
}