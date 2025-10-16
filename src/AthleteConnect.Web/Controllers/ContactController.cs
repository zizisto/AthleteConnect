using AthleteConnect.Application.Handlers.ContactMessageHandlers;
using AthleteConnect.Application.Interfaces.Contacts;
using AthleteConnect.Domain.Entities.Contacts;
using Microsoft.AspNetCore.Mvc;

namespace AthleteConnect.Web.Controllers
{
    [Route("[controller]")]
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;
        private readonly IContactHandler _contactHandler; // Add this field

        public ContactController(IContactService contactService, IContactHandler contactHandler) // Update constructor
        {
            _contactService = contactService;
            _contactHandler = contactHandler; // Initialize the field
        }

        public IActionResult Index()
        {
            var contactInfo = _contactService.GetContactInfo();
            return View(contactInfo);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string name, string email, string message)
        {
            var contactMessage = new ContactMessage
            {
                Name = name,
                Email = email,
                Message = message
            };

            await _contactHandler.HandleAsync(contactMessage);

            TempData["Success"] = "Thank you for contacting us!";
            return RedirectToAction("Index");
        }
    }
}
