using Microsoft.AspNetCore.Mvc;
using ResumeProject.Entities;
using ResumeProject.Context;

namespace ResumeProject.Controllers
{
    public class CertificateController : Controller
    {
        private readonly ResumeContext _context;

        public CertificateController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult CertificateList()
        {
            var values = _context.Certificates.ToList();
            return View(values);
        }
        public IActionResult DeleteCertificate(int id)
        {
            var values = _context.Certificates.Find(id);
            _context.Certificates.Remove(values);
            _context.SaveChanges();
            return RedirectToAction("CertificateList");
        }
        [HttpGet]
        public IActionResult UpdateCertificate(int id)
        {
            var values = _context.Certificates.Find(id);
            return View(values);
        }

        [HttpPost]
        public IActionResult UpdateCertificate(Certificate certificate)
        {
           
            _context.Certificates.Update(certificate);
            _context.SaveChanges();
            return RedirectToAction("CertificateList");
        }
        [HttpGet]
        public IActionResult CreateCertificate()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateCertificate(Certificate certificate)
        {
            _context.Certificates.Add(certificate);
            _context.SaveChanges();
            return RedirectToAction("CertificateList");
        }
    }
}
