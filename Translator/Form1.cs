namespace Translator;

public partial class Form1 : Form
{
    private readonly CeviriServisi _servis = new();
    private readonly CeviriGecmisi _gecmis = new();

    private readonly ComboBox _cmbKaynak = new();
    private readonly ComboBox _cmbHedef = new();
    private readonly Button _btnDegistir = new();
    private readonly Button _btnCevir = new();
    private readonly Button _btnKaydet = new();
    private readonly TextBox _txtGirdi = new();
    private readonly TextBox _txtCikti = new();
    private readonly Label _lblSayac = new();
    private readonly ListBox _lstGecmis = new();
    private readonly ProgressBar _progress = new();
    private readonly StatusStrip _durum = new();
    private readonly ToolStripStatusLabel _durumYazi = new();

    public Form1()
    {
        InitializeComponent();
        ArayuzuKur();
    }

    private void ArayuzuKur()
    {
        Text = "YMH219 - Çok Dilli Çeviri (MyMemory API)";
        ClientSize = new Size(860, 560);
        MinimumSize = new Size(860, 560);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        _cmbKaynak.SetBounds(12, 12, 200, 28);
        _cmbHedef.SetBounds(260, 12, 200, 28);
        foreach (var c in new[] { _cmbKaynak, _cmbHedef })
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Items.AddRange(DilListesi.Tumu);
        }
        _cmbKaynak.SelectedIndex = 0;   // Türkçe
        _cmbHedef.SelectedIndex = 1;    // İngilizce

        _btnDegistir.Text = "⇄";
        _btnDegistir.SetBounds(218, 11, 36, 30);
        _btnDegistir.Click += (_, _) => DilleriDegistir();

        _btnCevir.Text = "Çevir (Ctrl+Enter)";
        _btnCevir.SetBounds(480, 10, 150, 32);
        _btnCevir.Click += async (_, _) => await CevirAsync();

        _btnKaydet.Text = "Geçmişi Kaydet";
        _btnKaydet.SetBounds(640, 10, 120, 32);
        _btnKaydet.Click += (_, _) => GecmisiKaydet();

        _txtGirdi.SetBounds(12, 52, 410, 180);
        _txtGirdi.Multiline = true;
        _txtGirdi.ScrollBars = ScrollBars.Vertical;
        _txtGirdi.MaxLength = 2000;   // gerçek sınır serviste kontrol edilir
        _txtGirdi.Font = new Font("Segoe UI", 11);
        _txtGirdi.TextChanged += (_, _) => SayaciGuncelle();

        _txtCikti.SetBounds(438, 52, 410, 180);
        _txtCikti.Multiline = true;
        _txtCikti.ReadOnly = true;
        _txtCikti.ScrollBars = ScrollBars.Vertical;
        _txtCikti.Font = new Font("Segoe UI", 11);
        _txtCikti.BackColor = Color.WhiteSmoke;

        _lblSayac.SetBounds(12, 236, 410, 20);
        SayaciGuncelle();

        var lblGecmis = new Label { Text = "Çeviri Geçmişi (çift tıklayarak geri yükle)", Left = 12, Top = 264, Width = 400 };
        _lstGecmis.SetBounds(12, 286, 836, 220);
        _lstGecmis.HorizontalScrollbar = true;
        _lstGecmis.DoubleClick += (_, _) => GecmistenYukle();

        _progress.SetBounds(12, 512, 836, 8);
        _progress.Style = ProgressBarStyle.Marquee;
        _progress.Visible = false;

        _durum.Items.Add(_durumYazi);
        DurumYaz("Hazır.");

        Controls.AddRange(new Control[]
        {
            _cmbKaynak, _btnDegistir, _cmbHedef, _btnCevir, _btnKaydet,
            _txtGirdi, _txtCikti, _lblSayac, lblGecmis, _lstGecmis, _progress, _durum
        });

        KeyDown += async (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await CevirAsync();
            }
        };
    }

    private async Task CevirAsync()
    {
        if (!_btnCevir.Enabled) return;   // devam eden istek varken tekrar basılmasın

        var kaynak = (Dil)_cmbKaynak.SelectedItem!;
        var hedef = (Dil)_cmbHedef.SelectedItem!;
        string metin = _txtGirdi.Text;

        try
        {
            Mesgul(true);
            DurumYaz("Çevriliyor...");

            string ceviri = await _servis.CevirAsync(metin, kaynak, hedef);

            _txtCikti.Text = ceviri;
            var sonuc = new CeviriSonucu(DateTime.Now, kaynak.Kod, hedef.Kod, metin.Trim(), ceviri);
            _gecmis.Ekle(sonuc);
            GecmisiYenile();
            DurumYaz("Çeviri tamamlandı.");
        }
        catch (CeviriHatasi ex)
        {
            _txtCikti.Clear();
            DurumYaz("Hata: " + ex.Message);
            MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            DurumYaz("Beklenmeyen hata.");
            MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Mesgul(false);
        }
    }

    private void Mesgul(bool mesgul)
    {
        _btnCevir.Enabled = !mesgul;
        _progress.Visible = mesgul;
        UseWaitCursor = mesgul;
    }

    private void DilleriDegistir()
    {
        (_cmbKaynak.SelectedIndex, _cmbHedef.SelectedIndex) =
            (_cmbHedef.SelectedIndex, _cmbKaynak.SelectedIndex);

        // Çıktıyı girdiye taşı: gidiş-dönüş çeviri denemek kolaylaşır
        if (!string.IsNullOrWhiteSpace(_txtCikti.Text))
        {
            _txtGirdi.Text = _txtCikti.Text;
            _txtCikti.Clear();
        }
    }

    private void SayaciGuncelle()
    {
        int n = _txtGirdi.Text.Length;
        _lblSayac.Text = $"{n} / {CeviriServisi.MaxKarakter} karakter";
        _lblSayac.ForeColor = n > CeviriServisi.MaxKarakter ? Color.Firebrick : Color.DimGray;
    }

    private void GecmisiYenile()
    {
        _lstGecmis.Items.Clear();
        foreach (var k in _gecmis.Kayitlar)
            _lstGecmis.Items.Add($"{k.Zaman:HH:mm:ss}  [{k.KaynakDil}→{k.HedefDil}]  {k.Metin}  =>  {k.Ceviri}");
    }

    private void GecmistenYukle()
    {
        int i = _lstGecmis.SelectedIndex;
        if (i < 0 || i >= _gecmis.Kayitlar.Count) return;

        var k = _gecmis.Kayitlar[i];
        _txtGirdi.Text = k.Metin;
        _txtCikti.Text = k.Ceviri;
        SecimiAyarla(_cmbKaynak, k.KaynakDil);
        SecimiAyarla(_cmbHedef, k.HedefDil);
    }

    private static void SecimiAyarla(ComboBox cmb, string kod)
    {
        for (int i = 0; i < cmb.Items.Count; i++)
            if (cmb.Items[i] is Dil d && d.Kod == kod) { cmb.SelectedIndex = i; return; }
    }

    private void GecmisiKaydet()
    {
        if (_gecmis.Kayitlar.Count == 0)
        {
            MessageBox.Show("Kaydedilecek çeviri geçmişi yok.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "ceviri_gecmisi.json" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _gecmis.Kaydet(dlg.FileName);
            DurumYaz("Geçmiş kaydedildi: " + dlg.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DurumYaz(string yazi) => _durumYazi.Text = yazi;
}