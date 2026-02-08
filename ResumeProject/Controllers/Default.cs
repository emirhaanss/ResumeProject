using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ResumeProject.Controllers
{
    [AllowAnonymous]

    public class Default : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
