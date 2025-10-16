using AthleteConnect.Application.Abstractions.Messaging;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Models.Messaging;

namespace AthleteConnect.Application.Abstractions.Messaging.Handlers
{
    public class MessageNotificationHandler : MessageHandlerBase
    {
        private readonly INotificationService _notificationService;

        public MessageNotificationHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public override async Task HandleAsync(SendMessageRequest request, CancellationToken cancellationToken = default)
        {
            await _notificationService.SendNotificationAsync(request.ReceiverId, "New message received.");
            await base.HandleAsync(request, cancellationToken);
        }
    }
}