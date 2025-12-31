using Microsoft.AspNetCore.Mvc;

namespace OyunTasarımı.Controllers
{
    public class CareersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}