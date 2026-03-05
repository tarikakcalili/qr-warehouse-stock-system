using Ben.Data;
using Ben.Models;
using Ben.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Ben.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Kayit()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Kayit(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction("Kayit_Success", new { name = product.ProductName });
            }
            return View(product);
        }

        public IActionResult Kayit_Success(string name)
        {
            ViewBag.Name = name;
            return View();
        }
        [HttpGet]
        public IActionResult Process(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return View("ProductNotFound");
            }

            var vm = new ProductStoreViewModel
            {
                Product = product,
                Sections = _context.Sections.ToList()
            };

            return View(vm);
        }

        public IActionResult ShowProductList()
        {
            var products = _context.Products.ToList();

            return View(products);
        }
    }
}
