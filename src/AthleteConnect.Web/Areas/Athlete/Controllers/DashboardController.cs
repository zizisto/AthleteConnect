using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AthleteConnect.Web.Areas.Athlete.Controllers
{
    [Area("Athlete")]
    [Authorize(Roles = "StudentAthlete")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
    }
}
