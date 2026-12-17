namespace YMH219_Translator;

public partial class Form1 : Form
{
    List<Dil> diller = new List<Dil>();
    CeviriServisi servis = new CeviriServisi();
    List<CeviriKaydi> gecmis = new List<CeviriKaydi>();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        diller.Add(new Dil("Türkçe", "tr"));
        diller.Add(new Dil("İngilizce", "en"));
        diller.Add(new Dil("Almanca", "de"));
        diller.Add(new Dil("Fransızca", "fr"));
        diller.Add(new Dil("İspanyolca", "es"));
        diller.Add(new Dil("İtalyanca", "it"));
        diller.Add(new Dil("Rusça", "ru"));
        diller.Add(new Dil("Arapça", "ar"));
        diller.Add(new Dil("Japonca", "ja"));

        foreach (Dil dil in diller)
        {
            cmbKaynak.Items.Add(dil);
            cmbHedef.Items.Add(dil);
        }
        cmbKaynak.SelectedIndex = 0;
        cmbHedef.SelectedIndex = 1;

        // Sütunları listenin genişliğine göre böl, ekran ölçeği farklı olunca yana taşmasın
        int genislik = lvGecmis.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        colSaat.Width = genislik * 11 / 100;
        colDiller.Width = genislik * 11 / 100;
        colMetin.Width = genislik * 39 / 100;
        colCeviri.Width = genislik * 39 / 100;
    }

    private void btnDegistir_Click(object sender, EventArgs e)
    {
        int kaynakSira = cmbKaynak.SelectedIndex;
        cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
        cmbHedef.SelectedIndex = kaynakSira;

        // Çeviri yapılmışsa çeviriyi kaynak kutusuna al, ters yönde çevrilebilsin
        if (txtSonuc.Text != "")
        {
            txtKaynak.Text = txtSonuc.Text;
            txtSonuc.Text = "";
        }
    }

    private void txtKaynak_TextChanged(object sender, EventArgs e)
    {
        lblKarakter.Text = txtKaynak.TextLength + " / " + txtKaynak.MaxLength;
    }

    private async void btnCevir_Click(object sender, EventArgs e)
    {
        Dil kaynak = (Dil)cmbKaynak.SelectedItem!;
        Dil hedef = (Dil)cmbHedef.SelectedItem!;

        if (txtKaynak.Text.Trim() == "")
        {
            MessageBox.Show("Çevrilecek bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (kaynak.Kod == hedef.Kod)
        {
            MessageBox.Show("Kaynak ve hedef dil aynı olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        // ↔ düğmesi uzun bir çeviriyi kaynağa taşıyabiliyor, MaxLength koddan atanan metni sınırlamıyor
        if (txtKaynak.TextLength > txtKaynak.MaxLength)
        {
            MessageBox.Show("Metin en fazla " + txtKaynak.MaxLength + " karakter olabilir (şu an " + txtKaynak.TextLength + ").",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // İstek sürerken tekrar basılmasın
        btnCevir.Enabled = false;
        lblDurum.Text = "Çevriliyor...";
        txtSonuc.Text = "";

        // İstek sürerken kutu değiştirilirse geçmişe yanlış metin yazılmasın
        string metin = txtKaynak.Text;
        try
        {
            string ceviri = await servis.CevirAsync(metin, kaynak.Kod, hedef.Kod);
            txtSonuc.Text = ceviri;
            lblDurum.Text = "Çevrildi: " + kaynak.Ad + " → " + hedef.Ad;
            GecmiseEkle(new CeviriKaydi(DateTime.Now, kaynak, hedef, metin, ceviri));
        }
        catch (CeviriHatasi ex)
        {
            lblDurum.Text = "Çeviri yapılamadı";
            MessageBox.Show(ex.Message, "Çeviri hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblDurum.Text = "Çeviri yapılamadı";
            MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnCevir.Enabled = true;
        }
    }

    private void btnKopyala_Click(object sender, EventArgs e)
    {
        if (txtSonuc.Text == "")
        {
            return;
        }
        Clipboard.SetText(txtSonuc.Text);
        lblDurum.Text = "Çeviri panoya kopyalandı";
    }

    private void GecmiseEkle(CeviriKaydi kayit)
    {
        gecmis.Add(kayit);

        // Listede tek satırda görünsün
        ListViewItem satir = new ListViewItem(kayit.Zaman.ToString("HH:mm:ss"));
        satir.SubItems.Add(kayit.Kaynak.Kod + " → " + kayit.Hedef.Kod);
        satir.SubItems.Add(kayit.Metin.Replace(Environment.NewLine, " "));
        satir.SubItems.Add(kayit.Ceviri.Replace(Environment.NewLine, " "));
        satir.Tag = kayit;

        // En yeni çeviri en üstte
        lvGecmis.Items.Insert(0, satir);
    }

    private void lvGecmis_ItemActivate(object sender, EventArgs e)
    {
        if (lvGecmis.SelectedItems.Count == 0)
        {
            return;
        }
        CeviriKaydi kayit = (CeviriKaydi)lvGecmis.SelectedItems[0].Tag!;

        cmbKaynak.SelectedItem = kayit.Kaynak;
        cmbHedef.SelectedItem = kayit.Hedef;
        txtKaynak.Text = kayit.Metin;
        txtSonuc.Text = kayit.Ceviri;
        lblDurum.Text = kayit.Zaman.ToString("HH:mm:ss") + " çevirisi geri yüklendi";
    }

    private void btnGecmisKaydet_Click(object sender, EventArgs e)
    {
        if (gecmis.Count == 0)
        {
            MessageBox.Show("Kaydedilecek çeviri yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "Metin dosyası (*.txt)|*.txt";
        dialog.FileName = "ceviri-gecmisi-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".txt";
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        string icerik = "";
        foreach (CeviriKaydi kayit in gecmis)
        {
            icerik += kayit.DosyaMetni() + Environment.NewLine;
        }

        try
        {
            File.WriteAllText(dialog.FileName, icerik);
            lblDurum.Text = gecmis.Count + " çeviri kaydedildi: " + Path.GetFileName(dialog.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGecmisTemizle_Click(object sender, EventArgs e)
    {
        if (gecmis.Count == 0)
        {
            return;
        }
        DialogResult cevap = MessageBox.Show(gecmis.Count + " çeviri listeden silinsin mi?", "Geçmişi temizle",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap == DialogResult.Yes)
        {
            gecmis.Clear();
            lvGecmis.Items.Clear();
            lblDurum.Text = "Geçmiş temizlendi";
        }
    }
}
