namespace Translator;

public record Dil(string Kod, string Ad)
{
    public override string ToString() => Ad;
}

public record CeviriSonucu(
    DateTime Zaman,
    string KaynakDil,
    string HedefDil,
    string Metin,
    string Ceviri);

public static class DilListesi
{
    public static readonly Dil[] Tumu =
    {
        new("tr", "Türkçe"),
        new("en", "İngilizce"),
        new("de", "Almanca"),
        new("fr", "Fransızca"),
        new("es", "İspanyolca"),
        new("it", "İtalyanca"),
        new("pt", "Portekizce"),
        new("ru", "Rusça"),
        new("ar", "Arapça"),
        new("ja", "Japonca"),
        new("zh-CN", "Çince (Basitleştirilmiş)"),
        new("nl", "Felemenkçe"),
    };
}

/// <summary>Kullanıcıya gösterilmesi güvenli, anlaşılır mesaj taşıyan hata.</summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
}