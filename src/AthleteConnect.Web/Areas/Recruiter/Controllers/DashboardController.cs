using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AthleteConnect.Web.Areas.Recruiter.Controllers
{
    [Area("Recruiter")]
    [Authorize(Roles = "Recruiter,Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
    }
}
