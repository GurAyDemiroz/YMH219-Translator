namespace YMH219_Translator;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblKaynak = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new Button();
        lblHedef = new Label();
        cmbHedef = new ComboBox();
        txtKaynak = new TextBox();
        txtSonuc = new TextBox();
        lblKarakter = new Label();
        btnCevir = new Button();
        btnKopyala = new Button();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblGecmis = new Label();
        lvGecmis = new ListView();
        colSaat = new ColumnHeader();
        colDiller = new ColumnHeader();
        colMetin = new ColumnHeader();
        colCeviri = new ColumnHeader();
        btnGecmisTemizle = new Button();
        btnGecmisKaydet = new Button();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // lblKaynak
        //
        lblKaynak.AutoSize = true;
        lblKaynak.Location = new Point(12, 16);
        lblKaynak.Name = "lblKaynak";
        lblKaynak.Size = new Size(82, 20);
        lblKaynak.TabIndex = 7;
        lblKaynak.Text = "Kaynak dil:";
        //
        // cmbKaynak
        //
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.FormattingEnabled = true;
        cmbKaynak.Location = new Point(100, 12);
        cmbKaynak.Name = "cmbKaynak";
        cmbKaynak.Size = new Size(292, 28);
        cmbKaynak.TabIndex = 0;
        //
        // btnDegistir
        //
        btnDegistir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDegistir.Location = new Point(398, 11);
        btnDegistir.Name = "btnDegistir";
        btnDegistir.Size = new Size(36, 30);
        btnDegistir.TabIndex = 1;
        btnDegistir.Text = "↔";
        btnDegistir.UseVisualStyleBackColor = true;
        btnDegistir.Click += btnDegistir_Click;
        //
        // lblHedef
        //
        lblHedef.AutoSize = true;
        lblHedef.Location = new Point(440, 16);
        lblHedef.Name = "lblHedef";
        lblHedef.Size = new Size(76, 20);
        lblHedef.TabIndex = 8;
        lblHedef.Text = "Hedef dil:";
        //
        // cmbHedef
        //
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.FormattingEnabled = true;
        cmbHedef.Location = new Point(528, 12);
        cmbHedef.Name = "cmbHedef";
        cmbHedef.Size = new Size(292, 28);
        cmbHedef.TabIndex = 2;
        //
        // txtKaynak
        //
        txtKaynak.Font = new Font("Segoe UI", 10F);
        txtKaynak.Location = new Point(12, 50);
        txtKaynak.MaxLength = 500;
        txtKaynak.Multiline = true;
        txtKaynak.Name = "txtKaynak";
        txtKaynak.PlaceholderText = "Çevrilecek metni yazın...";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.Size = new Size(380, 200);
        txtKaynak.TabIndex = 3;
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        //
        // txtSonuc
        //
        txtSonuc.BackColor = Color.White;
        txtSonuc.Font = new Font("Segoe UI", 10F);
        txtSonuc.Location = new Point(440, 50);
        txtSonuc.Multiline = true;
        txtSonuc.Name = "txtSonuc";
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.Size = new Size(380, 200);
        txtSonuc.TabIndex = 6;
        //
        // lblKarakter
        //
        lblKarakter.AutoSize = true;
        lblKarakter.ForeColor = Color.DimGray;
        lblKarakter.Location = new Point(12, 263);
        lblKarakter.Name = "lblKarakter";
        lblKarakter.Size = new Size(55, 20);
        lblKarakter.TabIndex = 9;
        lblKarakter.Text = "0 / 500";
        //
        // btnCevir
        //
        btnCevir.Location = new Point(292, 256);
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(100, 34);
        btnCevir.TabIndex = 4;
        btnCevir.Text = "Çevir";
        btnCevir.UseVisualStyleBackColor = true;
        btnCevir.Click += btnCevir_Click;
        //
        // btnKopyala
        //
        btnKopyala.Location = new Point(720, 256);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(100, 34);
        btnKopyala.TabIndex = 5;
        btnKopyala.Text = "Kopyala";
        btnKopyala.UseVisualStyleBackColor = true;
        btnKopyala.Click += btnKopyala_Click;
        //
        // statusStrip1
        //
        statusStrip1.ImageScalingSize = new Size(20, 20);
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip1.Location = new Point(0, 556);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(832, 26);
        statusStrip1.SizingGrip = false;
        statusStrip1.TabIndex = 10;
        statusStrip1.Text = "statusStrip1";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(46, 20);
        lblDurum.Text = "Hazır";
        //
        // lblGecmis
        //
        lblGecmis.AutoSize = true;
        lblGecmis.Location = new Point(12, 302);
        lblGecmis.Name = "lblGecmis";
        lblGecmis.Size = new Size(420, 20);
        lblGecmis.TabIndex = 14;
        lblGecmis.Text = "Çeviri geçmişi (çift tıklayınca ya da Enter ile geri yüklenir)";
        //
        // lvGecmis
        //
        lvGecmis.Columns.AddRange(new ColumnHeader[] { colSaat, colDiller, colMetin, colCeviri });
        lvGecmis.FullRowSelect = true;
        lvGecmis.GridLines = true;
        lvGecmis.Location = new Point(12, 326);
        lvGecmis.MultiSelect = false;
        lvGecmis.Name = "lvGecmis";
        lvGecmis.Size = new Size(808, 180);
        lvGecmis.TabIndex = 11;
        lvGecmis.UseCompatibleStateImageBehavior = false;
        lvGecmis.View = View.Details;
        lvGecmis.ItemActivate += lvGecmis_ItemActivate;
        //
        // colSaat
        //
        colSaat.Text = "Saat";
        colSaat.Width = 80;
        //
        // colDiller
        //
        colDiller.Text = "Diller";
        colDiller.Width = 90;
        //
        // colMetin
        //
        colMetin.Text = "Metin";
        colMetin.Width = 290;
        //
        // colCeviri
        //
        colCeviri.Text = "Çeviri";
        colCeviri.Width = 300;
        //
        // btnGecmisTemizle
        //
        btnGecmisTemizle.Location = new Point(520, 514);
        btnGecmisTemizle.Name = "btnGecmisTemizle";
        btnGecmisTemizle.Size = new Size(140, 34);
        btnGecmisTemizle.TabIndex = 12;
        btnGecmisTemizle.Text = "Geçmişi temizle";
        btnGecmisTemizle.UseVisualStyleBackColor = true;
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;
        //
        // btnGecmisKaydet
        //
        btnGecmisKaydet.Location = new Point(666, 514);
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisKaydet.Size = new Size(154, 34);
        btnGecmisKaydet.TabIndex = 13;
        btnGecmisKaydet.Text = "TXT olarak kaydet";
        btnGecmisKaydet.UseVisualStyleBackColor = true;
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(832, 582);
        Controls.Add(btnGecmisKaydet);
        Controls.Add(btnGecmisTemizle);
        Controls.Add(lvGecmis);
        Controls.Add(lblGecmis);
        Controls.Add(statusStrip1);
        Controls.Add(btnKopyala);
        Controls.Add(btnCevir);
        Controls.Add(lblKarakter);
        Controls.Add(txtSonuc);
        Controls.Add(txtKaynak);
        Controls.Add(cmbHedef);
        Controls.Add(lblHedef);
        Controls.Add(btnDegistir);
        Controls.Add(cmbKaynak);
        Controls.Add(lblKaynak);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Translator";
        Load += Form1_Load;
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblKaynak;
    private ComboBox cmbKaynak;
    private Button btnDegistir;
    private Label lblHedef;
    private ComboBox cmbHedef;
    private TextBox txtKaynak;
    private TextBox txtSonuc;
    private Label lblKarakter;
    private Button btnCevir;
    private Button btnKopyala;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private Label lblGecmis;
    private ListView lvGecmis;
    private ColumnHeader colSaat;
    private ColumnHeader colDiller;
    private ColumnHeader colMetin;
    private ColumnHeader colCeviri;
    private Button btnGecmisTemizle;
    private Button btnGecmisKaydet;
}
