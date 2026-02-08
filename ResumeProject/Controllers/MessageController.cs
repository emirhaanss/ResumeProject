using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;
using ResumeProject.Entities;

namespace ResumeProject.Controllers
{
    public class MessageController : Controller
    {
        private readonly ResumeContext _context;

        public MessageController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult MessageList()
        {
            var values = _context.Messages.ToList();
            return View(values);
        }
        public IActionResult MessageDetails(int id)
        {
            var value = _context.Messages.Find(id);

            if (value == null)
                return NotFound();

            // DETAYA GİRİNCE OKUNDU YAP
            if (!value.IsRead)
            {
                value.IsRead = true;
                _context.SaveChanges();
            }

            return View(value);
        }
        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            _context.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("MessageList");
        }

        [HttpPost]
        public IActionResult SendMessage(Message message) //CV SİTESİNDEKİ MESAJ GÖNDERME FORMU
        {
            message.SendDate = DateTime.Now;
            message.IsRead = false;

            _context.Messages.Add(message);
            _context.SaveChanges();

            return RedirectToAction("Index", "Default");
        }

    }
}
