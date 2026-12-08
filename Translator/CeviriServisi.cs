using System.Net;
using System.Text.Json;

namespace Translator;

/// <summary>MyMemory API ile çeviri yapar. Arayüzden bağımsızdır.</summary>
public sealed class CeviriServisi
{
    public const int MaxKarakter = 500;
    private const string Adres = "https://api.mymemory.translated.net/get";

    // HttpClient tek örnek olarak yeniden kullanılır (her istekte yenisi açılmaz).
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };

    public async Task<string> CevirAsync(
        string metin, Dil kaynak, Dil hedef, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi("Lütfen çevrilecek bir metin girin.");
        if (metin.Length > MaxKarakter)
            throw new CeviriHatasi($"Metin en fazla {MaxKarakter} karakter olabilir (şu an {metin.Length}).");
        if (kaynak.Kod == hedef.Kod)
            throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

        string url = $"{Adres}?q={Uri.EscapeDataString(metin.Trim())}" +
                     $"&langpair={Uri.EscapeDataString($"{kaynak.Kod}|{hedef.Kod}")}";

        try
        {
            using var yanit = await Http.GetAsync(url, ct);

            if (yanit.StatusCode == HttpStatusCode.TooManyRequests)
                throw new CeviriHatasi("Çok fazla istek gönderildi. Biraz bekleyip tekrar deneyin.");
            if (!yanit.IsSuccessStatusCode)
                throw new CeviriHatasi($"Servis hata döndürdü (HTTP {(int)yanit.StatusCode}).");

            string json = await yanit.Content.ReadAsStringAsync(ct);
            return Cozumle(json);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi("Servise ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            // İptal edilmediği halde TaskCanceled geldiyse zaman aşımıdır.
            throw new CeviriHatasi("İstek zaman aşımına uğradı. Daha sonra tekrar deneyin.", ex);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi("Servisten beklenmeyen bir yanıt alındı.", ex);
        }
    }

    private static string Cozumle(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var kok = doc.RootElement;

        // responseStatus bazen sayı (200), bazen metin ("403") gelir.
        int durum = 200;
        if (kok.TryGetProperty("responseStatus", out var d))
        {
            durum = d.ValueKind == JsonValueKind.Number
                ? d.GetInt32()
                : int.TryParse(d.GetString(), out var n) ? n : 0;
        }

        string? metin = kok.TryGetProperty("responseData", out var rd) &&
                        rd.TryGetProperty("translatedText", out var tt)
            ? tt.GetString()
            : null;

        if (durum != 200)
        {
            string detay = kok.TryGetProperty("responseDetails", out var det) ? det.GetString() ?? "" : "";
            throw new CeviriHatasi($"Servis çeviriyi yapamadı (kod {durum}). {detay}".Trim());
        }

        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

        // Günlük kota dolunca servis, hata yerine uyarı metnini çeviri diye döndürür.
        if (metin.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
            throw new CeviriHatasi("Günlük ücretsiz çeviri kotası doldu. Yarın tekrar deneyin.");

        return WebUtility.HtmlDecode(metin);   // &#39; gibi kodları düzeltir
    }
}