using Ben.Models;
using Microsoft.AspNetCore.Mvc;
using Ben.Data;
using System;

namespace Ben.Controllers
{
    public class StoreController : Controller
    {
        private readonly AppDbContext _context;

        public StoreController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddToStore(int productId, int sectionId)
        {
            bool alreadyInStore = _context.Stores
                .Any(s => s.ProductId == productId && s.FromStoreExit == null);
            if (alreadyInStore)
            {
                ViewBag.ProductId = productId;
                ViewBag.ErrorMessage = "Bu ürün zaten seçilen bölümde, depoda mevcut.";
                return View("StoreError");
            }

            var storeEntry = new Store
            {
                ProductId = productId,
                SectionId = sectionId,  
                ToStoreRegister = DateTime.Now,
                FromStoreExit = null
            };

            _context.Stores.Add(storeEntry);
            _context.SaveChanges();

            return View("StoreSuccess");
        }



        public IActionResult ShowStoreList()
        {
            var stores = _context.Stores.ToList();

            return View(stores);
        }
        [HttpPost]
        public IActionResult RemoveFromStore(int productId)
        {
            var storeEntry = _context.Stores
                .FirstOrDefault(s => s.ProductId == productId && s.FromStoreExit == null);

            if (storeEntry == null)
            {
                TempData["ErrorMessage"] = "Bu ürün depoda kayıtlı değil.";
                return View("StoreActionError");
            }

            storeEntry.FromStoreExit = DateTime.Now;
            _context.SaveChanges();

            return View("StoreActionSuccess");
        }

    }
}
