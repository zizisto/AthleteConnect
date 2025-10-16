using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Models.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace AthleteConnect.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
        {
            try
            {
                var result = await _messageService.SendMessageAsync(request);
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("conversation/{conversationId}")]
        public async Task<IActionResult> GetConversation(Guid conversationId)
        {
            var messages = await _messageService.GetConversationMessagesAsync(conversationId);
            return Ok(messages);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetMessagesByUser(Guid userId)
        {
            var messages = await _messageService.GetMessagesByUserAsync(userId);
            return Ok(messages);
        }
    }


}
