# Rune

**Rune**, oyuncuların dijital oyunları keşfedebileceği, inceleyebileceği ve kütüphanelerine ekleyebileceği bir oyun platformudur.

Modern ve kullanıcı odaklı bir deneyim sunmak amacıyla geliştirilen Rune, oyun mağazası ve dijital oyun ekosistemini tek bir platformda bir araya getirmeyi hedefler.

## Özellikler

- **Oyun Mağazası:** Oyunları keşfetme ve inceleme.
- **Oyun Detayları:** Açıklamalar, görseller, videolar ve sistem gereksinimleri.
- **Kullanıcı Hesapları:** Kayıt olma, giriş yapma ve hesap yönetimi.
- **Alışveriş Sepeti:** Oyunları sepete ekleme ve satın alma akışı.
- **Kütüphane:** Kullanıcının oyunlarını görüntüleyebileceği alan.
- **Yönetim Paneli:** Oyun ekleme, düzenleme ve silme işlemleri.
- **Kategoriler:** Oyunları türlerine göre keşfetme.

## Teknolojiler

- C#
- ASP.NET Core MVC
- Entity Framework Core
- ASP.NET Core Identity
- PostgreSQL
- HTML5
- CSS3
- JavaScript
- Bootstrap
- Git & GitHub

## Proje Durumu

**Beta Development**

Rune aktif olarak geliştirilmektedir. Yeni özellikler, iyileştirmeler ve hata düzeltmeleri üzerinde çalışılmaktadır.

## Veritabanı

Geliştirme ortamı `App_Data/rune-dev.db`, yayın ortamı `App_Data/rune.db` dosyasında SQLite kullanır. Yeni veritabanları başlangıç oyun kataloğu ile mağazanın banner ve ücretsiz oyun içeriklerini kaynak koddan alır; kullanıcı hesapları ve yerel veritabanındaki sonradan yapılan yönetici değişiklikleri taşınmaz. Yayın ortamında kalıcı depolama varsa `Database__SqlitePath` değişkeni bu kalıcı diskteki dosya yoluna ayarlanmalıdır.

## Geliştirici

**LerwyN**

GitHub: https://github.com/LerwyN

---

*Rune is built for players.*
