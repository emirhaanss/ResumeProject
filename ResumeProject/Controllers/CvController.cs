using Microsoft.AspNetCore.Mvc;
using ResumeProject.Context;
using ResumeProject.Entities;

namespace ResumeProject.Controllers
{
    public class CvController : Controller
    {
        private readonly ResumeContext _context;

        public CvController(ResumeContext context)
        {
            _context = context;
        }

        // CV SAYFASI
        [HttpGet]
        public IActionResult UpdateCv()
        {
            var value = _context.Cvs.FirstOrDefault();
            return View(value);
        }

        // CV YÜKLE / GÜNCELLE
        [HttpPost]
        public async Task<IActionResult> UpdateCv(IFormFile cvFile)
        {
            if (cvFile == null || cvFile.Length == 0)
                return RedirectToAction("UpdateCv");

            // benzersiz dosya adı
            var fileName = "cv_" + Guid.NewGuid() + ".pdf";

            // wwwroot/cv yolu
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/cv");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);

            // dosyayı kaydet
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await cvFile.CopyToAsync(stream);
            }

            // db kayıt kontrol (tek cv mantığı)
            var cv = _context.Cvs.FirstOrDefault();

            if (cv == null)
            {
                Cv newCv = new Cv();
                newCv.CvUrl = "/cv/" + fileName;
                _context.Cvs.Add(newCv);
            }
            else
            {
                cv.CvUrl = "/cv/" + fileName;
                _context.Cvs.Update(cv);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("AboutList", "About");
        }
        public IActionResult DownloadCv()
        {
            var cv = _context.Cvs.FirstOrDefault();

            if (cv == null)
                return NotFound();

            // wwwroot içindeki gerçek dosya yolu
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + cv.CvUrl);

            if (!System.IO.File.Exists(path))
                return NotFound();

            var bytes = System.IO.File.ReadAllBytes(path);

            return File(bytes, "application/pdf", "CV.pdf");
        }
    }
}
