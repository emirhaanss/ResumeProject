using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;
using System.ComponentModel;

namespace ResumeProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultExperienceComponentPartial : ViewComponent
    {
        private readonly ResumeContext _context;

        public _DefaultExperienceComponentPartial(ResumeContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var value = _context.Experiences.ToList();
            return View(value);
        }
    }
}
