using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;

namespace ResumeProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultAboutComponentPartial : ViewComponent
    {
        private readonly ResumeContext _context;

        public _DefaultAboutComponentPartial(ResumeContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.CountReferances = _context.Testimonials.Count();
            ViewBag.CountCertificate = _context.Certificates.Count();
            ViewBag.CountPortfolio = _context.Portfolios.Count();
            var values = _context.Abouts.FirstOrDefault();
            return View(values);
        }
    }
}
