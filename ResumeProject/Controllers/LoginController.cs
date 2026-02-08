using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;

namespace ResumeProject.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly ResumeContext _context;

        public LoginController(ResumeContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string password, string username)
        {
            var admin = _context.Admins.FirstOrDefault(x => x.Username == username && x.Password == password);
            if (admin != null)
            {
                HttpContext.Session.SetString("LoginUser", admin.Username);
                return RedirectToAction("DashboardList","Dashboard");
            }
            ViewBag.Error = "Kullanıcı adı veya şifre hatalı";
            return View();
        }
    }
}
