namespace OyunTasarımı.Models
{
    public class Game
    {
        // İngilizce (Varsayılan)
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // YENİ: Türkçe Karşılıkları (Bunları eklemezsek hata verir)
        public string TitleTR { get; set; } = string.Empty;       
        public string DescriptionTR { get; set; } = string.Empty; 

        // Medya Dosyaları
        public string VideoUrl { get; set; } = string.Empty;
        public string BackgroundImageUrl { get; set; } = string.Empty;
    }
}