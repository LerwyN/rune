using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RUNE.Models.ReleaseNotes;

namespace RUNE.Database;

public static class ReleaseNoteSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, string currentVersion)
    {
        // Keep the previous release dated Dec 11 and publish today's notes as the current version.
        var previousVersion = "Beta 0.1.1";
        var previousReleaseDate = new DateOnly(2026, 12, 11);
        var releaseDate = new DateOnly(2026, 12, 18);
        var notes = new[]
        {
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Yönetim paneline altı slayta kadar banner görseli, başlığı, açıklaması ve düğme bağlantısını düzenleme alanı eklendi.",
                DisplayOrder = 1
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Ücretsiz oyunlar için katalogdan bağımsız görsel ve bitiş tarihi belirleme, kalan süreyi gösterme desteği eklendi.",
                DisplayOrder = 2
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Yönetim panelindeki indirim yüzdesi alanı normal fiyattan indirimli fiyatı otomatik hesaplıyor ve önizliyor.",
                DisplayOrder = 3
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Göz At için filtre ve oyun listesi tasarımlı, oyun verisi ve filtre işlevi içermeyen ayrı test sayfası eklendi.",
                DisplayOrder = 4
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Ayarlar menüsüne sayfa değiştirmeden açılan yatay, mobil uyumlu örnek pencere eklendi.",
                DisplayOrder = 5
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Ana sayfa vitrin bölümleri öne çıkanlar, çok satanlar, yakında gelecekler, ücretsiz oyunlar, indirimler ve yeni çıkanlar sırasına alındı.",
                DisplayOrder = 6
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Oyun kartlarında indirim rozeti görselin sol altına taşındı; beyaz rozet, siyah yazı, fiyat hizası ve kart metin boşlukları düzenlendi.",
                DisplayOrder = 7
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Ayarlar penceresindeki simgeler, kapatma düğmesi ve ayırıcı çizgiler yenilendi; kullanıcı adı ve e-posta alanları sadeleştirildi.",
                DisplayOrder = 8
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Hesap menüsündeki kullanıcı adı ve simge hover olduğunda birlikte gri vurgulanıyor.",
                DisplayOrder = 9
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Removed,
                Description = "Göz At bağlantısının ana sayfa içinde kaydırma davranışı kaldırıldı; ayrı sayfa açacak şekilde değiştirildi.",
                DisplayOrder = 10
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Removed,
                Description = "Ayarlar örneğinden sahte Rune kullanıcı adı ve e-posta değerleri, web sitesi ve saat dilimi alanları çıkarıldı.",
                DisplayOrder = 11
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Removed,
                Description = "Ayarlar menüsündeki Üyeler ve Çalışma Alanı başlıkları kaldırılıp yerlerine Genel Ayarlar seçenekleri eklendi.",
                DisplayOrder = 12
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Mağaza kataloğuna God of War Ragnarök eklendi.",
                DisplayOrder = 13
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Mağaza kataloğuna VALORANT eklendi.",
                DisplayOrder = 14
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Mağaza kataloğuna Cyberpunk 2077 eklendi.",
                DisplayOrder = 15
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Mağaza kataloğuna Minecraft eklendi.",
                DisplayOrder = 16
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Mağaza kataloğuna Tomb Raider: Legacy of Atlantis eklendi.",
                DisplayOrder = 17
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Oyun detay sayfasına minimum ve önerilen sistem gereksinimleri eklendi. Şu anda bu bilgiler yalnızca Red Dead Redemption 2 için mevcut.",
                DisplayOrder = 18
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Oyun detay sayfasının arka planı, oyunun görselindeki baskın renge uyum sağlayacak şekilde güncellendi.",
                DisplayOrder = 19
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Ana sayfa banner görselleri yenilendi; geçişler ve sayfa etkileşimleri daha akıcı hale getirildi.",
                DisplayOrder = 20
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Ücretsiz oyunlar bölümünün görseli yenilendi.",
                DisplayOrder = 21
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Fixed,
                Description = "Hesaba giriş sırasında kullanıcı adı ve parola doğrulamasında görülen sorunlar giderildi.",
                DisplayOrder = 22
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Fixed,
                Description = "Hesap oluşturma ve kayıt sırasında karşılaşılan hatalar giderildi.",
                DisplayOrder = 23
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Fixed,
                Description = "Banner yönetiminde Hediye Et ve İstek Listesine Ekle seçeneklerinin aynı anda etkinleştirilmesi sağlandı.",
                DisplayOrder = 24
            }
        };

        foreach (var previousReleaseNote in notes.Where(note => note.DisplayOrder <= 12))
        {
            previousReleaseNote.Version = previousVersion;
            previousReleaseNote.ReleaseDate = previousReleaseDate;
        }

        var existingNotes = await context.Notes
            .Where(note => note.Version == currentVersion || note.Version == previousVersion)
            .ToListAsync();

        foreach (var seededNote in notes)
        {
            var existing = existingNotes.FirstOrDefault(note => note.Description == seededNote.Description);
            if (existing is null)
            {
                context.Notes.Add(seededNote);
                continue;
            }

            existing.Version = seededNote.Version;
            existing.ReleaseDate = seededNote.ReleaseDate;
            existing.Category = seededNote.Category;
            existing.DisplayOrder = seededNote.DisplayOrder;
        }

        await context.SaveChangesAsync();
    }
}


