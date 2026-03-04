using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CvWeb.Data;
using CvWeb.Models;

namespace CvWeb.Controllers
{
    public class AdminController : Controller
    {
        private readonly CvDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminController(CvDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string kullaniciadi, string sifre)
        {
            // Önce veritabanında kullanıcıyı ara
            var user = _context.Logins.FirstOrDefault(x => x.Kullaniciadi == kullaniciadi && x.Sifre == sifre);
            
            // Varsayılan admin hesabı (veritabanında kullanıcı yoksa veya şifre yanlışsa)
            if (user == null && kullaniciadi == "admin" && sifre == "admin123")
            {
                HttpContext.Session.SetString("AdminUser", kullaniciadi);
                return RedirectToAction("Dashboard");
            }
            
            if (user != null)
            {
                HttpContext.Session.SetString("AdminUser", kullaniciadi);
                return RedirectToAction("Dashboard");
            }
            
            ViewData["Error"] = "Kullanıcı adı veya şifre hatalı! (Deneme: admin / admin123)";
            return View();
        }

        public IActionResult Dashboard()
        {
            var adminUser = HttpContext.Session.GetString("AdminUser");
            if (string.IsNullOrEmpty(adminUser))
            {
                return RedirectToAction("Login");
            }

            var about = _context.Abouts.ToList();
            var skills = _context.Skills.ToList();
            var education = _context.Educations.ToList();
            var experience = _context.Experiences.ToList();
            var awards = _context.Awards.ToList();
            var interests = _context.Interests.ToList();
            var contacts = _context.Contacts.ToList();

            ViewData["About"] = about;
            ViewData["Skills"] = skills;
            ViewData["Education"] = education;
            ViewData["Experience"] = experience;
            ViewData["Awards"] = awards;
            ViewData["Interests"] = interests;
            ViewData["Contacts"] = contacts;

            return View();
        }

        // About Actions
        [HttpGet]
        public IActionResult EditAbout(int id)
        {
            About about;
            if (id == 0)
            {
                about = new About();
            }
            else
            {
                about = _context.Abouts.Find(id);
            }
            return View(about);
        }

[HttpPost]
        public IActionResult EditAbout(int Id, string Ad, string Soyad, string Adres, string Telefon, string Mail, string Aciklama, IFormFile? ResimDosyasi)
        {
            if (Id == 0)
            {
                // Yeni kayıt ekle
                var newAbout = new About
                {
                    Ad = Ad,
                    Soyad = Soyad,
                    Adres = Adres,
                    Telefon = Telefon,
                    Mail = Mail,
                    Aciklama = Aciklama ?? string.Empty
                };
                
                // Resim yükleme işlemi
                if (ResimDosyasi != null && ResimDosyasi.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ResimDosyasi.FileName);
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
                    
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        ResimDosyasi.CopyTo(fileStream);
                    }
                    
                    newAbout.Resim = "/images/" + fileName;
                }
                
                _context.Abouts.Add(newAbout);
            }
            else
            {
                // Mevcut kaydı güncelle
                var existingAbout = _context.Abouts.Find(Id);
                if (existingAbout != null)
                {
                    existingAbout.Ad = Ad;
                    existingAbout.Soyad = Soyad;
                    existingAbout.Adres = Adres;
                    existingAbout.Telefon = Telefon;
                    existingAbout.Mail = Mail;
                    existingAbout.Aciklama = Aciklama ?? string.Empty;
                    
                    // Yeni resim yüklendiyse güncelle
                    if (ResimDosyasi != null && ResimDosyasi.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ResimDosyasi.FileName);
                        var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
                        
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }
                        
                        var filePath = Path.Combine(uploadsFolder, fileName);
                        
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            ResimDosyasi.CopyTo(fileStream);
                        }
                        
                        existingAbout.Resim = "/images/" + fileName;
                    }
                }
            }
            
            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }

        // Skills Actions
        [HttpGet]
        public IActionResult AddSkill()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddSkill(Skills skill)
        {
            if (ModelState.IsValid)
            {
                _context.Skills.Add(skill);
                _context.SaveChanges();
                return RedirectToAction("Dashboard");
            }
            return View(skill);
        }

        public IActionResult DeleteSkill(int id)
        {
            var skill = _context.Skills.Find(id);
            if (skill != null)
            {
                _context.Skills.Remove(skill);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        // Education Actions
        [HttpGet]
        public IActionResult AddEducation()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddEducation(Education education)
        {
            if (ModelState.IsValid)
            {
                _context.Educations.Add(education);
                _context.SaveChanges();
                return RedirectToAction("Dashboard");
            }
            return View(education);
        }

        public IActionResult DeleteEducation(int id)
        {
            var education = _context.Educations.Find(id);
            if (education != null)
            {
                _context.Educations.Remove(education);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        // Experience Actions
        [HttpGet]
        public IActionResult AddExperience()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddExperience(Experience experience)
        {
            if (ModelState.IsValid)
            {
                _context.Experiences.Add(experience);
                _context.SaveChanges();
                return RedirectToAction("Dashboard");
            }
            return View(experience);
        }

        public IActionResult DeleteExperience(int id)
        {
            var experience = _context.Experiences.Find(id);
            if (experience != null)
            {
                _context.Experiences.Remove(experience);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        // Awards Actions
        [HttpGet]
        public IActionResult AddAward()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddAward(Awards award)
        {
            if (ModelState.IsValid)
            {
                _context.Awards.Add(award);
                _context.SaveChanges();
                return RedirectToAction("Dashboard");
            }
            return View(award);
        }

        public IActionResult DeleteAward(int id)
        {
            var award = _context.Awards.Find(id);
            if (award != null)
            {
                _context.Awards.Remove(award);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        // Interests Actions
        [HttpGet]
        public IActionResult AddInterest()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddInterest(Interests interests)
        {
            if (ModelState.IsValid)
            {
                _context.Interests.Add(interests);
                _context.SaveChanges();
                return RedirectToAction("Dashboard");
            }
            return View(interests);
        }

        [HttpGet]
        public IActionResult EditInterests()
        {
            var interests = _context.Interests.FirstOrDefault();
            if (interests == null)
            {
                interests = new Interests();
            }
            return View(interests);
        }

        [HttpPost]
        public IActionResult EditInterests(int Id, string Aciklama1, string Acikalama2)
        {
            if (Id == 0)
            {
                var newInterests = new Interests
                {
                    Aciklama1 = Aciklama1,
                    Acikalama2 = Acikalama2
                };
                _context.Interests.Add(newInterests);
            }
            else
            {
                var existingInterests = _context.Interests.Find(Id);
                if (existingInterests != null)
                {
                    existingInterests.Aciklama1 = Aciklama1;
                    existingInterests.Acikalama2 = Acikalama2;
                }
            }
            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }

        public IActionResult DeleteInterest(int id)
        {
            var interests = _context.Interests.Find(id);
            if (interests != null)
            {
                _context.Interests.Remove(interests);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        // About Actions - Delete
        public IActionResult DeleteAbout(int id)
        {
            var about = _context.Abouts.Find(id);
            if (about != null)
            {
                _context.Abouts.Remove(about);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        // Contact Messages
        public IActionResult DeleteContact(int id)
        {
            var contact = _context.Contacts.Find(id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}

