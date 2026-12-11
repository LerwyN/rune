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
        // The current beta entry is refreshed on startup so existing local databases
        // receive the same notes and date without creating a new version.
        var releaseDate = new DateOnly(2026, 12, 11);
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
            }
        };

        var existingNotes = await context.Notes
            .Where(note => note.Version == currentVersion)
            .ToListAsync();

        foreach (var seededNote in notes)
        {
            var existing = existingNotes.FirstOrDefault(note => note.Description == seededNote.Description);
            if (existing is null)
            {
                context.Notes.Add(seededNote);
                continue;
            }

            existing.ReleaseDate = seededNote.ReleaseDate;
            existing.Category = seededNote.Category;
            existing.DisplayOrder = seededNote.DisplayOrder;
        }

        await context.SaveChangesAsync();
    }
}


