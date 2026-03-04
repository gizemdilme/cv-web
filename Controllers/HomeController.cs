using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CvWeb.Data;
using CvWeb.Models;
using CvWeb.Services;

namespace CvWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly CvDbContext _context;
        private readonly IPdfService _pdfService;

        public HomeController(CvDbContext context, IPdfService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        public IActionResult Index()
        {
            var about = _context.Abouts.FirstOrDefault();
            var skills = _context.Skills.ToList();
            var interests = _context.Interests.FirstOrDefault();
            
            ViewData["About"] = about;
            ViewData["Skills"] = skills;
            ViewData["Interests"] = interests;
            
            return View();
        }

        public IActionResult About()
        {
            var about = _context.Abouts.FirstOrDefault();
            return View(about);
        }

        public IActionResult Education()
        {
            var education = _context.Educations.ToList();
            return View(education);
        }

        public IActionResult Experience()
        {
            var experience = _context.Experiences.ToList();
            return View(experience);
        }

        public IActionResult Skills()
        {
            var skills = _context.Skills.ToList();
            return View(skills);
        }

        public IActionResult Awards()
        {
            var awards = _context.Awards.ToList();
            return View(awards);
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(Contact contact)
        {
            if (ModelState.IsValid)
            {
                contact.Tarih = DateTime.UtcNow;
                _context.Contacts.Add(contact);
                _context.SaveChanges();
                TempData["Success"] = "Mesajınız başarıyla gönderildi!";
                return RedirectToAction("Contact");
            }
            return View(contact);
        }

        public IActionResult DownloadPdf()
        {
            try
            {
                var pdfBytes = _pdfService.GenerateCvPdf();
                var about = _context.Abouts.FirstOrDefault();
                var fileName = string.IsNullOrEmpty(about?.Ad) 
                    ? "ozgecmis.pdf" 
                    : $"{about.Ad}_{about.Soyad}_Ozgecmis.pdf";
                
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "PDF oluşturulurken bir hata oluştu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}

