using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;

namespace ResumeProject.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ResumeContext _context;

        public DashboardController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult DashboardList()
        {
            // 1. İstatistikleri ViewBag ile Gönderiyoruz
            ViewBag.MessageCount = _context.Messages.Count();

            // Okunmamış mesajları çekiyoruz
            ViewBag.UnreadMessageCount = _context.Messages.Where(x => x.IsRead == false).Count();

            ViewBag.PorfolioCount = _context.Portfolios.Count();

            // 2. Son Gelen 3 Mesajı Çekiyoruz
            // Id'e göre tersten sıralayıp (en yeni üstte) ilk 3 tanesini alıyoruz.
            ViewBag.LastThreeMessages = _context.Messages
                                                .OrderByDescending(x => x.MessageId)
                                                .Take(3)
                                                .ToList();
            ViewBag.NameSurname = _context.Abouts.Select(x => x.NameSurname).FirstOrDefault();
            // 3. Model olarak About listesini gönderiyoruz
            var values = _context.Abouts.ToList();

            return View(values);
        }
    }
}
