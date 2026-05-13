using IsAuds.Domain.Dto.Email;

namespace IsAuds.Service.Interface;

public interface IEmailQueue
{
    Task EnqueueAsync(EmailMessage message);
}