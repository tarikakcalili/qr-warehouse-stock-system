using Ben.Data;
using Ben.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ben.Controllers
{
    public class SectionController : Controller
    {
        private readonly AppDbContext _context;

        public SectionController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult _ShowSectionList()
        {
            var sections = _context.Sections
                .OrderBy(s => s.SectionId)
                .ToList();

            return PartialView("_ShowSectionList", sections);
        }

        [HttpGet]
        public IActionResult CreateSection()
        {
            var lastSection = _context.Sections
                .OrderByDescending(s => s.SectionId)
                .FirstOrDefault();

            string newCode = "A1";

            if (lastSection != null)
            {
                string lastCode = lastSection.SectionName;
                char letter = lastCode[0];
                int number = int.Parse(lastCode.Substring(1));

                if (number < 10)
                    number++;
                else
                {
                    letter = (char)(letter + 1);
                    number = 1;
                }

                newCode = $"{letter}{number}";
            }

            var newSection = new Section
            {
                SectionName = newCode
            };
            _context.Sections.Add(newSection);
            _context.SaveChanges();

            ViewBag.SuccessMessage = $"Bölüm '{newCode}' oluşturuldu!";

            var allSections = _context.Sections
                .OrderBy(s => s.SectionId)
                .ToList();

            return View(allSections); 
        }
    }
}
