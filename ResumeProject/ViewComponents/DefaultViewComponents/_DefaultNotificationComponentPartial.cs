using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;

namespace ResumeProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultNotificationComponentPartial : ViewComponent
    {
        private readonly ResumeContext _context;

        public _DefaultNotificationComponentPartial(ResumeContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Messages
                .Where(x => !x.IsRead)
                .OrderByDescending(x => x.SendDate)
                .Take(5)
                .ToList();
            return View(values);
        }
    }

}
