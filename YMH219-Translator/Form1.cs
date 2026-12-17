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

        // İstek sürerken tekrar basılmasın
        btnCevir.Enabled = false;
        lblDurum.Text = "Çevriliyor...";
        txtSonuc.Text = "";

        string ceviri = await servis.CevirAsync(txtKaynak.Text, kaynak.Kod, hedef.Kod);
        txtSonuc.Text = ceviri;

        lblDurum.Text = "Çevrildi: " + kaynak.Ad + " → " + hedef.Ad;
        btnCevir.Enabled = true;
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
