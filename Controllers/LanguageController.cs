using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace OyunTasarımı.Controllers
{
    public class LanguageController : Controller
    {
        public IActionResult ChangeLanguage(string culture, string returnUrl)
        {
            // Gelen dil bilgisini (tr-TR veya en-US) alıp çereze (Cookie) kaydediyoruz
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            // İşlem bitince kullanıcıyı geldiği sayfaya geri gönderiyoruz
            return LocalRedirect(returnUrl);
        }
    }
}