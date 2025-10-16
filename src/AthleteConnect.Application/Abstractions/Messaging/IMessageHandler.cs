using AthleteConnect.Application.Models.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Abstractions.Messaging
{
    public interface IMessageHandler
    {
        Task HandleAsync(SendMessageRequest request, CancellationToken cancellationToken = default);
        IMessageHandler SetNext(IMessageHandler next);
    }
}
