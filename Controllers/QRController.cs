using Microsoft.AspNetCore.Mvc;
using System.Drawing.Imaging;
using Ben.Services;

namespace Ben.Controllers
{
    public class QRController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                ViewBag.ErrorMessage = "QR kod alanı boş olamaz!";
                return View("Index");
            }

            var qrCode = QrCodeGeneratorService.GenerateQrCode(text);

            using var stream = new MemoryStream();
            qrCode.Save(stream, ImageFormat.Png);

            string base64 = Convert.ToBase64String(stream.ToArray());
            ViewBag.QrImage = $"data:image/png;base64,{base64}";

            return View("Index");
        }
        public IActionResult Scan()
        {
            return View();
        }
        
    }
}