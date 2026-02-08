using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;

namespace ResumeProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultProfileComponentPartial : ViewComponent
    {
        private readonly ResumeContext _context;

        public _DefaultProfileComponentPartial(ResumeContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var value=_context.Abouts.ToList();
            return View(value);
        }
    }
}
