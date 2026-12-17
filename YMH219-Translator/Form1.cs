namespace YMH219_Translator;

public partial class Form1 : Form
{
    List<Dil> diller = new List<Dil>();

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
}
