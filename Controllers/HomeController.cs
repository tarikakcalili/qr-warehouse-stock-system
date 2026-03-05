using Ben.Models;
using Microsoft.AspNetCore.Mvc; 

namespace Ben.Controllers
{
    public class HomeController : Controller 
    {
        public IActionResult Index() 
        {
            return View(); 
        }
    }
}

