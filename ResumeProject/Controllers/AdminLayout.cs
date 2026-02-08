using Microsoft.AspNetCore.Mvc;

namespace ResumeProject.Controllers
{
    public class AdminLayout : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
