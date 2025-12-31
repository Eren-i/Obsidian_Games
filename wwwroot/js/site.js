document.addEventListener("DOMContentLoaded", function () {
    
    // Sayfadaki tüm videoları bul
    const videos = document.querySelectorAll('video');

    // Gözlemci (Observer) oluştur
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            // Video ekrana girdiyse (%40'ı görünürse)
            if (entry.isIntersecting) {
                entry.target.play(); // OYNAT
            } else {
                entry.target.pause(); // DURDUR (Performans için)
            }
        });
    }, { threshold: 0.4 }); // %40 görünürlük ayarı

    // Her videoyu gözlemle
    videos.forEach(video => {
        observer.observe(video);
    });
});