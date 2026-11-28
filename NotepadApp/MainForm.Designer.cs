namespace NotepadApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            mnuDosya = new ToolStripMenuItem();
            mnuYeni = new ToolStripMenuItem();
            mnuKaydet = new ToolStripMenuItem();
            mnuDisaAktar = new ToolStripMenuItem();
            mnuAyrac1 = new ToolStripSeparator();
            mnuYenidenYukle = new ToolStripMenuItem();
            mnuAyrac2 = new ToolStripSeparator();
            mnuCikis = new ToolStripMenuItem();
            mnuDuzen = new ToolStripMenuItem();
            mnuSil = new ToolStripMenuItem();
            lblAra = new Label();
            txtAra = new TextBox();
            cmbFiltreKategori = new ComboBox();
            lstNotlar = new ListBox();
            lblNotSayisi = new Label();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            lblTarih = new Label();
            rtbIcerik = new RichTextBox();
            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            saveFileDialog = new SaveFileDialog();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip
            //
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuDuzen });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(900, 24);
            //
            // mnuDosya
            //
            mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuYeni, mnuKaydet, mnuDisaAktar, mnuAyrac1, mnuYenidenYukle, mnuAyrac2, mnuCikis });
            mnuDosya.Name = "mnuDosya";
            mnuDosya.Text = "&Dosya";
            //
            mnuYeni.Name = "mnuYeni";
            mnuYeni.ShortcutKeys = Keys.Control | Keys.N;
            mnuYeni.Text = "Yeni Not";
            mnuYeni.Click += BtnYeni_Click;
            //
            mnuKaydet.Name = "mnuKaydet";
            mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
            mnuKaydet.Text = "Notu Kaydet";
            mnuKaydet.Click += BtnKaydet_Click;
            //
            mnuDisaAktar.Name = "mnuDisaAktar";
            mnuDisaAktar.ShortcutKeys = Keys.Control | Keys.E;
            mnuDisaAktar.Text = ".txt Olarak Dışa Aktar...";
            mnuDisaAktar.Click += BtnDisaAktar_Click;
            //
            mnuYenidenYukle.Name = "mnuYenidenYukle";
            mnuYenidenYukle.Text = "Notları Dosyadan Yeniden Yükle";
            mnuYenidenYukle.Click += MnuYenidenYukle_Click;
            //
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Text = "Çıkış";
            mnuCikis.Click += (s, e) => Close();
            //
            // mnuDuzen
            //
            mnuDuzen.DropDownItems.AddRange(new ToolStripItem[] { mnuSil });
            mnuDuzen.Name = "mnuDuzen";
            mnuDuzen.Text = "Dü&zen";
            //
            mnuSil.Name = "mnuSil";
            mnuSil.Text = "Seçili Notu Sil";
            mnuSil.Click += BtnSil_Click;
            //
            // lblAra
            //
            lblAra.AutoSize = true;
            lblAra.Location = new Point(12, 39);
            lblAra.Name = "lblAra";
            lblAra.Text = "Ara:";
            //
            // txtAra
            //
            txtAra.Location = new Point(48, 35);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Başlıkta veya içerikte ara...";
            txtAra.Size = new Size(222, 23);
            txtAra.TextChanged += Filtre_Changed;
            //
            // cmbFiltreKategori
            //
            cmbFiltreKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreKategori.Location = new Point(12, 66);
            cmbFiltreKategori.Name = "cmbFiltreKategori";
            cmbFiltreKategori.Size = new Size(258, 23);
            cmbFiltreKategori.SelectedIndexChanged += Filtre_Changed;
            //
            // lstNotlar
            //
            lstNotlar.DrawMode = DrawMode.OwnerDrawFixed;
            lstNotlar.Font = new Font("Segoe UI", 10F);
            lstNotlar.IntegralHeight = false;
            lstNotlar.ItemHeight = 42;
            lstNotlar.Location = new Point(12, 97);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(258, 418);
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            lstNotlar.DrawItem += LstNotlar_DrawItem;
            //
            // lblNotSayisi
            //
            lblNotSayisi.ForeColor = Color.DimGray;
            lblNotSayisi.Location = new Point(12, 520);
            lblNotSayisi.Name = "lblNotSayisi";
            lblNotSayisi.Size = new Size(258, 20);
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBaslik.Location = new Point(286, 39);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Başlık:";
            //
            // txtBaslik
            //
            txtBaslik.Font = new Font("Segoe UI", 11F);
            txtBaslik.Location = new Point(358, 34);
            txtBaslik.MaxLength = 100;
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(530, 27);
            txtBaslik.TextChanged += Editor_Changed;
            //
            // lblKategori
            //
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKategori.Location = new Point(286, 72);
            lblKategori.Name = "lblKategori";
            lblKategori.Text = "Kategori:";
            //
            // cmbKategori
            //
            cmbKategori.Location = new Point(358, 68);
            cmbKategori.MaxLength = 40;
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(190, 23);
            cmbKategori.TextChanged += Editor_Changed;
            //
            // lblTarih
            //
            lblTarih.ForeColor = Color.DimGray;
            lblTarih.Location = new Point(556, 72);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(332, 20);
            lblTarih.TextAlign = ContentAlignment.TopRight;
            //
            // rtbIcerik
            //
            rtbIcerik.AcceptsTab = true;
            rtbIcerik.Font = new Font("Segoe UI", 11F);
            rtbIcerik.Location = new Point(286, 100);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(602, 395);
            rtbIcerik.TextChanged += Editor_Changed;
            //
            // btnYeni
            //
            btnYeni.Location = new Point(286, 503);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(120, 34);
            btnYeni.Text = "➕ Yeni Not";
            btnYeni.Click += BtnYeni_Click;
            //
            // btnKaydet
            //
            btnKaydet.BackColor = Color.FromArgb(46, 125, 50);
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(414, 503);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(120, 34);
            btnKaydet.Text = "💾 Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += BtnKaydet_Click;
            //
            // btnSil
            //
            btnSil.Location = new Point(542, 503);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(120, 34);
            btnSil.Text = "🗑 Sil";
            btnSil.Click += BtnSil_Click;
            //
            // btnDisaAktar
            //
            btnDisaAktar.Location = new Point(738, 503);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(150, 34);
            btnDisaAktar.Text = "📄 .txt Dışa Aktar";
            btnDisaAktar.Click += BtnDisaAktar_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip.Location = new Point(0, 548);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(900, 22);
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // saveFileDialog
            //
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            saveFileDialog.Title = "Notu .txt olarak dışa aktar";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 570);
            Controls.Add(lblAra);
            Controls.Add(txtAra);
            Controls.Add(cmbFiltreKategori);
            Controls.Add(lstNotlar);
            Controls.Add(lblNotSayisi);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblKategori);
            Controls.Add(cmbKategori);
            Controls.Add(lblTarih);
            Controls.Add(rtbIcerik);
            Controls.Add(btnYeni);
            Controls.Add(btnKaydet);
            Controls.Add(btnSil);
            Controls.Add(btnDisaAktar);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri - YMH219";
            FormClosing += MainForm_FormClosing;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuDosya;
        private ToolStripMenuItem mnuYeni;
        private ToolStripMenuItem mnuKaydet;
        private ToolStripMenuItem mnuDisaAktar;
        private ToolStripSeparator mnuAyrac1;
        private ToolStripMenuItem mnuYenidenYukle;
        private ToolStripSeparator mnuAyrac2;
        private ToolStripMenuItem mnuCikis;
        private ToolStripMenuItem mnuDuzen;
        private ToolStripMenuItem mnuSil;
        private Label lblAra;
        private TextBox txtAra;
        private ComboBox cmbFiltreKategori;
        private ListBox lstNotlar;
        private Label lblNotSayisi;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblTarih;
        private RichTextBox rtbIcerik;
        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnDisaAktar;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
        private SaveFileDialog saveFileDialog;
    }
}
