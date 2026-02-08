using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using ResumeProject.Context;
using ResumeProject.Entities;

namespace ResumeProject.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ResumeContext _context;

        public ServicesController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult ServicesList()
        {
            var value = _context.Services.ToList();
            return View(value);
        }
        [HttpGet]
        public IActionResult CreateService()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateService(Service services)
        {
            _context.Services.Add(services);
            _context.SaveChanges();
            return RedirectToAction("ServicesList");
        }
        public IActionResult DeleteService(int id)
        {
            var value = _context.Services.Find(id);
            _context.Services.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("ServicesList");
        }
        [HttpGet]
        public IActionResult UpdateService(int id)
        {
            var value = _context.Services.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult UpdateService(Service service)
        {
            _context.Services.Update(service);
            _context.SaveChanges();
            return RedirectToAction("ServicesList");
        }
    }
}
