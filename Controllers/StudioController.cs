using Microsoft.AspNetCore.Mvc;

namespace OyunTasarımı.Controllers
{
    public class StudioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}