using System.Text.Json;

namespace Translator;

public class CeviriGecmisi
{
    private readonly List<CeviriSonucu> _kayitlar = new();

    public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

    public void Ekle(CeviriSonucu sonuc) => _kayitlar.Insert(0, sonuc);   // en yeni üstte

    public void Kaydet(string yol)
    {
        var secenek = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(yol, JsonSerializer.Serialize(_kayitlar, secenek));
    }
}