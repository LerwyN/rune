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
        const string decemberVersion = "Beta 0.1.2";
        var decemberReleaseDate = new DateOnly(2026, 12, 18);
        var releaseDate = new DateOnly(2026, 12, 28);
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
                Description = "Mobil banner’da sağa ve sola parmakla sürükleyerek oyunlar arasında geçiş desteği eklendi.",
                DisplayOrder = 13
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Mobil banner geçişleri, parmak hareketini takip edecek ve bırakınca yumuşakça tamamlanacak şekilde eklendi.",
                DisplayOrder = 14
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Banner geçişlerinde önceki ve sonraki oyun görselleri yanlarda gösteriliyor.",
                DisplayOrder = 15
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Bildirimler sayfası ve mobil menüden bildirimlere geçiş eklendi; bildirim alanı test aşaması mesajı gösteriyor.",
                DisplayOrder = 16
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Oyun kartlarına istek listesi düğmesi eklendi.",
                DisplayOrder = 17
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Banner ve oyun kartlarındaki istek listesi düğmelerinin görünümü ortaklaştırıldı.",
                DisplayOrder = 18
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Mobil mağaza araması ve Göz At menüsü küçük ekranlara göre düzenlendi.",
                DisplayOrder = 19
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Hamburger menüsündeki ikonlar, satır hizaları ve açılır dil listesi güncellendi.",
                DisplayOrder = 20
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Removed,
                Description = "Banner yan kartlarında kapak görseli yedeği kaldırıldı; yalnızca banner görseli olan oyunlar gösteriliyor.",
                DisplayOrder = 21
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Fixed,
                Description = "Oyun kartı üzerindeki bilgi panelinin detay bağlantılarına tıklamayı engellemesi düzeltildi.",
                DisplayOrder = 22
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Fixed,
                Description = "Oyun kartı carousel’inde normal tıklamanın sürükleme olarak algılanması düzeltildi.",
                DisplayOrder = 23
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Fixed,
                Description = "Banner sürüklemesinde bırakma sonrası ani görsel değişimi yumuşak geçişle değiştirildi.",
                DisplayOrder = 24
            }
        };

        var decemberNotes = new[]
        {
            (ReleaseNoteCategory.New, "Mağaza kataloğuna God of War Ragnarök eklendi."),
            (ReleaseNoteCategory.New, "Mağaza kataloğuna VALORANT eklendi."),
            (ReleaseNoteCategory.New, "Mağaza kataloğuna Cyberpunk 2077 eklendi."),
            (ReleaseNoteCategory.New, "Mağaza kataloğuna Minecraft eklendi."),
            (ReleaseNoteCategory.New, "Mağaza kataloğuna Tomb Raider: Legacy of Atlantis eklendi."),
            (ReleaseNoteCategory.New, "Oyun detay sayfasına minimum ve önerilen sistem gereksinimleri eklendi. Şu anda bu bilgiler yalnızca Red Dead Redemption 2 için mevcut."),
            (ReleaseNoteCategory.Updated, "Oyun detay sayfasının arka planı, oyunun görselindeki baskın renge uyum sağlayacak şekilde güncellendi."),
            (ReleaseNoteCategory.Updated, "Ana sayfa banner görselleri yenilendi; geçişler ve sayfa etkileşimleri daha akıcı hale getirildi."),
            (ReleaseNoteCategory.Updated, "Ücretsiz oyunlar bölümünün görseli yenilendi."),
            (ReleaseNoteCategory.Fixed, "Hesaba giriş sırasında kullanıcı adı ve parola doğrulamasında görülen sorunlar giderildi."),
            (ReleaseNoteCategory.Fixed, "Hesap oluşturma ve kayıt sırasında karşılaşılan hatalar giderildi."),
            (ReleaseNoteCategory.Fixed, "Banner seçeneklerinin birlikte etkinleştirilmesiyle ilgili sorun giderildi.")
        }.Select((item, index) => new ReleaseNote
        {
            Version = decemberVersion,
            ReleaseDate = decemberReleaseDate,
            Category = item.Item1,
            Description = item.Item2,
            DisplayOrder = index + 1
        }).ToArray();

        foreach (var previousReleaseNote in notes.Where(note => note.DisplayOrder <= 12))
        {
            previousReleaseNote.Version = previousVersion;
            previousReleaseNote.ReleaseDate = previousReleaseDate;
        }

        var existingNotes = await context.Notes
            .Where(note => note.Version == currentVersion || note.Version == previousVersion || note.Version == decemberVersion)
            .ToListAsync();

        foreach (var seededNote in decemberNotes)
        {
            var existing = existingNotes.FirstOrDefault(note => note.Description == seededNote.Description);
            if (existing is null) context.Notes.Add(seededNote);
            else
            {
                existing.Version = seededNote.Version;
                existing.ReleaseDate = seededNote.ReleaseDate;
                existing.Category = seededNote.Category;
                existing.DisplayOrder = seededNote.DisplayOrder;
            }
        }

        var currentDescriptions = notes.Where(note => note.Version == currentVersion)
            .Select(note => note.Description).ToHashSet(StringComparer.Ordinal);
        context.Notes.RemoveRange(existingNotes.Where(note => note.Version == currentVersion
            && !currentDescriptions.Contains(note.Description)));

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


