using Microsoft.AspNetCore.Mvc;

namespace OyunTasarımı.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        // Değişiklik: string yanına ? koyduk (Boş olabilir demek)
        public IActionResult SendMessage(string? email, string? subject, string? message)
        {
            TempData["IsSent"] = true;
            return RedirectToAction("Index");
        }
    }
}