using Microsoft.AspNetCore.Mvc;
using OyunTasarımı.Models; 

namespace OyunTasarımı.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var games = new List<Game>
            {
                // 1. OYUN (Mob Control)
                new Game { 
                    Title = "MOB CONTROL", 
                    Description = "The always fresh, oddly satisfying strategy game.", 
                    
                    // DÜZELTME: Görseldeki "mobcontrol.mp4"
                    VideoUrl = "/videos/mobcontrol.mp4", 
                    
                    BackgroundImageUrl = "/img/mobcontrol.jpg" 
                },
                
                // 2. OYUN (Block Jam 3D)
                new Game { 
                    Title = "BLOCK JAM 3D", 
                    Description = "An endlessly engaging puzzle hard to put down.", 
                    
                    // DÜZELTME: Görseldeki "color.mp4" (Bunu Block Jam için kullanıyoruz)
                    VideoUrl = "/videos/color.mp4", 
                    
                    BackgroundImageUrl = "/img/blockjam.png" 
                },
                
                // 3. OYUN (Collect Em All)
                new Game { 
                    Title = "COLLECT EM ALL", 
                    Description = "Connect the dots and clear the board.", 
                    
                    // DÜZELTME: Görseldeki "Collect.mp4" (Büyük 'C' harfine dikkat)
                    VideoUrl = "/videos/Collect.mp4", 
                    
                    BackgroundImageUrl = "/img/Collect.jpeg" 
                }
            };

            return View(games);
        }
    }
}