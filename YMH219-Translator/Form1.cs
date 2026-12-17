namespace YMH219_Translator;

public partial class Form1 : Form
{
    List<Dil> diller = new List<Dil>();
    CeviriServisi servis = new CeviriServisi();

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

        try
        {
            string ceviri = await servis.CevirAsync(txtKaynak.Text, kaynak.Kod, hedef.Kod);
            txtSonuc.Text = ceviri;
            lblDurum.Text = "Çevrildi: " + kaynak.Ad + " → " + hedef.Ad;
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
}
