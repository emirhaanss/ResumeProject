using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;

namespace ResumeProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultCvComponentPartial : ViewComponent
    {
        private readonly ResumeContext _context;

        public _DefaultCvComponentPartial(ResumeContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var value = _context.Cvs.FirstOrDefault();
            return View(value);
        }
    }
}
