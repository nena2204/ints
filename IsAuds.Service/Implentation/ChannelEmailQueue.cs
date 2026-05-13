using System.Threading.Channels;
using IsAuds.Domain.Dto.Email;
using IsAuds.Service.Interface;

namespace IsAuds.Service.Implentation;

public class ChannelEmailQueue: IEmailQueue
{
    private readonly Channel<EmailMessage> _channel;

    public ChannelEmailQueue(Channel<EmailMessage> channel)
    {
        _channel = channel;
    }


    public async Task EnqueueAsync(EmailMessage message)
    {
        await _channel.Writer.WriteAsync(message);
    }
}