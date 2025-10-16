using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AthleteConnect.Api.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        public async Task JoinConversation(string conversationId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, conversationId);
        }

        public async Task SendMessage(string conversationId, string message)
        {
            // TODO: Persist message via Application layer before broadcasting
            await Clients.Group(conversationId).SendAsync("ReceiveMessage", new
            {
                conversationId,
                message,
                from = Context.User?.Identity?.Name,
                at = DateTime.UtcNow
            });
        }
    }
}
