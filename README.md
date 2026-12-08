# YMH219 - Çok Dilli Çeviri Uygulaması (API)

Kullanıcının girdiği metni, MyMemory çeviri web servisine (API) asenkron istek göndererek başka bir dile çeviren Windows Forms uygulaması.

**Öğrenci:** Bilal Engin

## Ekran Görüntüleri

| Çeviri | Çevrimdışı hata mesajı |
|---|---|
|<img width="421" height="300" alt="translate1" src="https://github.com/user-attachments/assets/ce7394d7-8ece-4f10-a595-7f4149244d60" />|<img width="422" height="294" alt="translate2" src="https://github.com/user-attachments/assets/221a3b67-9017-48d8-b80e-355163a9273d" />
 

## Proje Amacı

HttpClient ile dış bir web servisine istek göndermek, async/await ile arayüzü bloklamadan çalışmak ve servisten dönen JSON cevabını System.Text.Json ile çözümlemek.

## Kullanılan API

**MyMemory Translation API** (anahtarsız, ücretsiz). Seçme nedenim: kayıt veya API anahtarı gerektirmez, bu yüzden repoda gizli bilgi bulunmaz ve proje klonlanıp doğrudan çalışır.

- Uç nokta: `GET https://api.mymemory.translated.net/get?q=<metin>&langpair=<kaynak>|<hedef>`
- Anonim kullanımda günlük karakter kotası vardır ve tek istekte en fazla 500 karakter gönderilir. Uygulama bu sınırı istek atmadan önce kontrol eder.

## Kullanılan Teknolojiler

- C# / .NET 8, Windows Forms
- `HttpClient` (System.Net.Http)
- `System.Text.Json`
- Ek NuGet paketi gerekmez, hepsi .NET ile gelir.

## Özellikler

- Kaynak ve hedef dil seçimi (hazır dil menüsü), dilleri tek tuşla değiştirme
- Asenkron çeviri: istek sürerken arayüz donmaz, ilerleme göstergesi çalışır
- Çeviri geçmişini listeleme, geçmişten bir kaydı tekrar açma
- Geçmişi JSON dosyasına kaydetme
- Hata yönetimi: boş metin, 500 karakter sınırı, aynı dil seçimi, internet yok, zaman aşımı, servis hatası, kota dolması. Uygulama hiçbir durumda kapanmaz.
- Ctrl+Enter ile hızlı çeviri

## Proje Yapısı

```
Translator/
├── Models.cs            Dil, CeviriSonucu, DilListesi, CeviriHatasi
├── CeviriServisi.cs     API çağrısı ve JSON çözümleme (arayüzden bağımsız)
├── CeviriGecmisi.cs     Geçmiş listesi ve dosyaya kaydetme
└── Form1.cs             Arayüz
```

Çeviri işlemi `CeviriServisi` sınıfında kapsüllenmiştir. Hatalar `CeviriHatasi` olarak fırlatılır ve arayüz bunu kullanıcıya gösterir.

## Kurulum ve Çalıştırma

1. Repoyu klonlayın ve `YMH219-Translator.sln` dosyasını Visual Studio 2022'de açın (.NET 8 SDK gerekir).
2. Başlangıç projesinin `Translator` olduğundan emin olup **Ctrl+F5** ile çalıştırın.
3. İnternet bağlantısı gerekir. API anahtarı veya ek ayar gerekmez.

## Bilinen Sınırlamalar

- Uygulama internet bağlantısı gerektirir. Çevrimdışıyken anlaşılır bir hata mesajı gösterilir.
- Anonim kullanımda günlük ücretsiz kota vardır. Kota dolarsa uygulama bunu bildirir.
- Tek seferde en fazla 500 karakter çevrilir. Uzun metinler için bölme eklenebilir.
- MyMemory çeviri belleği tabanlıdır, bazı cümlelerde çeviri kalitesi Google/DeepL düzeyinde değildir.
- Kaynak dil otomatik algılanmaz, kullanıcı seçer.

## Geliştirme Notları

- Çevrilen metni sesli okutma (System.Speech) eklenebilir.
- Uzun metinler cümlelere bölünüp parça parça çevrilebilir.
