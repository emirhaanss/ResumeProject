using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;

namespace ResumeProject.ViewComponents.DefaultViewComponents
{

    public class _DefaultCertificateComponentPartial : ViewComponent
    {
        private readonly ResumeContext _context;

        public _DefaultCertificateComponentPartial(ResumeContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var value = _context.Certificates.ToList();
            return View(value);
        }
    }
}
