using Microsoft.AspNetCore.Mvc;
using ITSRegistrationSystem.Data;
using ITSRegistrationSystem.Models;
using System.Linq;

namespace ITSRegistrationSystem.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistrationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET- Registration form code using get metjod
        public IActionResult Index()
        {
            return View();
        }

        // Form submission code using post method
        [HttpPost]
        public IActionResult Index(UserRegistration model)
        {
            if (ModelState.IsValid)
            {
                // Here I check if ITS ID is unique
                var exists = _context.UserRegistrations.Any(u => u.ITSID == model.ITSID);
                if (exists)
                {
                    ModelState.AddModelError("ITSID", "This ITS ID is already registered.");
                    return View(model);
                }

                _context.UserRegistrations.Add(model);
                _context.SaveChanges();
                ViewBag.Message = "Registration successful!";
                ModelState.Clear();
                return View();
            }

            return View(model);
        }
    }
}
