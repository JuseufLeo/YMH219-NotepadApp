namespace NotepadApp
{
    /// <summary>
    /// Not defteri ana penceresi. Soldaki listede notlar, sağda seçili notun düzenleme alanı bulunur.
    /// Her ekleme, güncelleme ve silmeden sonra notlar otomatik olarak JSON dosyasına kaydedilir;
    /// uygulama açılırken de dosyadan geri yüklenir.
    /// </summary>
    public partial class MainForm : Form
    {
        private const string TumKategoriler = "(Tüm kategoriler)";
        private const string FormBasligi = "Not Defteri - YMH219";

        // Notlar kullanıcının AppData klasöründe tutulur; program yeniden derlense de kaybolmaz
        private readonly NotDeposu depo = new NotDeposu(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp", "notlar.json"));

        // Listede her not iki satır çizilir: kalın başlık + gri kategori/tarih
        private readonly Font listeBaslikFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        private readonly Font listeAltFont = new Font("Segoe UI", 8.5F);

        private Not secili;          // düzenlenen not (null ise yeni not yazılıyor)
        private bool degisti;        // kaydedilmemiş değişiklik var mı
        private bool yukleniyor;     // alanlar koddan doldurulurken olaylar tetiklenmesin

        public MainForm()
        {
            InitializeComponent();
            NotlariYukle();
            YeniNotModu();
        }

        // ---------- Yükleme ----------

        private void NotlariYukle()
        {
            try
            {
                bool dosyaVar = depo.Yukle();
                Durum(dosyaVar
                    ? $"{depo.Notlar.Count} not dosyadan yüklendi."
                    : "Henüz not dosyası yok; ilk not kaydedildiğinde oluşturulacak.");
            }
            catch (NotYuklemeException ex)
            {
                MessageBox.Show(ex.Message + "\n\nUygulama boş not listesiyle açılacak.", "Not dosyası bozuk",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Durum("Not dosyası bozuktu; yedeği alındı, boş listeyle başlandı.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Not dosyası okunamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Durum("Not dosyası okunamadı.");
            }
            KategorileriYenile();
            ListeyiYenile(null);
        }

        private void MnuYenidenYukle_Click(object sender, EventArgs e)
        {
            if (!DegisiklikleriSor()) return;
            NotlariYukle();
            YeniNotModu();
        }

        // ---------- Liste ve filtre ----------

        private string SeciliFiltreKategori =>
            cmbFiltreKategori.SelectedIndex > 0 ? cmbFiltreKategori.SelectedItem as string : null;

        /// <summary>Not listesini arama ve kategori filtresine göre yeniden doldurur.</summary>
        private void ListeyiYenile(Not secilecek)
        {
            yukleniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not n in depo.Filtrele(txtAra.Text, SeciliFiltreKategori))
                lstNotlar.Items.Add(n);
            if (secilecek != null && lstNotlar.Items.Contains(secilecek))
                lstNotlar.SelectedItem = secilecek;
            lstNotlar.EndUpdate();
            yukleniyor = false;

            bool filtreVar = !string.IsNullOrWhiteSpace(txtAra.Text) || SeciliFiltreKategori != null;
            lblNotSayisi.Text = filtreVar
                ? $"{lstNotlar.Items.Count} / {depo.Notlar.Count} not gösteriliyor"
                : $"Toplam {depo.Notlar.Count} not";
        }

        private void KategorileriYenile()
        {
            yukleniyor = true;
            string filtre = SeciliFiltreKategori;
            string yazilan = cmbKategori.Text;
            List<string> kategoriler = depo.Kategoriler();

            cmbFiltreKategori.Items.Clear();
            cmbFiltreKategori.Items.Add(TumKategoriler);
            foreach (string k in kategoriler) cmbFiltreKategori.Items.Add(k);
            int i = filtre == null ? 0 : cmbFiltreKategori.Items.IndexOf(filtre);
            cmbFiltreKategori.SelectedIndex = i < 0 ? 0 : i;

            cmbKategori.Items.Clear();
            foreach (string k in kategoriler) cmbKategori.Items.Add(k);
            cmbKategori.Text = yazilan;
            yukleniyor = false;
        }

        private void Filtre_Changed(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            ListeyiYenile(secili);
        }

        private void LstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            if (lstNotlar.SelectedItem is not Not tiklanan || tiklanan == secili) return;

            if (!DegisiklikleriSor())
            {
                ListedeSec(secili);   // vazgeçildi: eski seçime dön
                return;
            }
            NotuGoster(tiklanan);
            ListedeSec(tiklanan);
        }

        /// <summary>Not listesindeki her satırı çizer: başlık ve altında kategori + son düzenleme tarihi.</summary>
        private void LstNotlar_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || lstNotlar.Items[e.Index] is not Not not) return;

            bool seciliSatir = (e.State & DrawItemState.Selected) != 0;
            Color anaRenk = seciliSatir ? SystemColors.HighlightText : SystemColors.ControlText;
            Color altRenk = seciliSatir ? SystemColors.HighlightText : Color.Gray;
            Rectangle r = e.Bounds;
            var bicim = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

            // Sığmayan uzun başlıklar "..." ile kısaltılır
            TextRenderer.DrawText(e.Graphics, not.Baslik, listeBaslikFont,
                new Rectangle(r.X + 6, r.Y + 3, r.Width - 10, r.Height / 2), anaRenk, bicim);
            string alt = (string.IsNullOrWhiteSpace(not.Kategori) ? "" : not.Kategori + "  ·  ")
                         + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
            TextRenderer.DrawText(e.Graphics, alt, listeAltFont,
                new Rectangle(r.X + 6, r.Y + r.Height / 2, r.Width - 10, r.Height / 2 - 2), altRenk, bicim);

            using (var cizgi = new Pen(Color.FromArgb(230, 230, 230)))
                e.Graphics.DrawLine(cizgi, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
            e.DrawFocusRectangle();
        }

        private void ListedeSec(Not not)
        {
            yukleniyor = true;
            if (not != null && lstNotlar.Items.Contains(not))
                lstNotlar.SelectedItem = not;
            else
                lstNotlar.ClearSelected();
            yukleniyor = false;
        }

        // ---------- Düzenleme alanı ----------

        private void NotuGoster(Not not)
        {
            yukleniyor = true;
            secili = not;
            txtBaslik.Text = not.Baslik;
            cmbKategori.Text = not.Kategori;
            rtbIcerik.Text = not.Icerik;
            lblTarih.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}   ·   Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            yukleniyor = false;
            DegisiklikDurumu(false);
        }

        private void YeniNotModu()
        {
            yukleniyor = true;
            secili = null;
            txtBaslik.Clear();
            cmbKategori.Text = "";
            rtbIcerik.Clear();
            lblTarih.Text = "Yeni not (henüz kaydedilmedi)";
            yukleniyor = false;
            ListedeSec(null);
            DegisiklikDurumu(false);
            ActiveControl = txtBaslik;   // yeni notta imleç başlık kutusunda olsun (form açılırken de çalışır)
        }

        private void Editor_Changed(object sender, EventArgs e)
        {
            if (!yukleniyor) DegisiklikDurumu(true);
        }

        /// <summary>Kaydedilmemiş değişiklik varsa pencere başlığına * ekler.</summary>
        private void DegisiklikDurumu(bool deger)
        {
            degisti = deger;
            Text = degisti ? FormBasligi + "  *" : FormBasligi;
            btnSil.Enabled = mnuSil.Enabled = secili != null;
            btnDisaAktar.Enabled = mnuDisaAktar.Enabled = secili != null;
        }

        /// <summary>
        /// Kaydedilmemiş değişiklik varsa kullanıcıya sorar.
        /// true: devam edilebilir (kaydedildi veya vazgeçildi), false: işlem iptal.
        /// </summary>
        private bool DegisiklikleriSor()
        {
            if (!degisti) return true;
            DialogResult cevap = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydedilsin mi?", "Not Defteri",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (cevap == DialogResult.Cancel) return false;
            if (cevap == DialogResult.Yes) return NotuKaydet();
            return true;
        }

        // ---------- Butonlar ----------

        private void BtnYeni_Click(object sender, EventArgs e)
        {
            if (DegisiklikleriSor())
            {
                YeniNotModu();
                Durum("Yeni not yazılıyor.");
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e) => NotuKaydet();

        /// <summary>Yeni notu ekler veya seçili notu günceller, ardından dosyaya kaydeder.</summary>
        private bool NotuKaydet()
        {
            bool yeni = secili == null;
            try
            {
                if (yeni)
                    secili = depo.Ekle(txtBaslik.Text, rtbIcerik.Text, cmbKategori.Text);
                else
                    depo.Guncelle(secili, txtBaslik.Text, rtbIcerik.Text, cmbKategori.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return false;
            }

            DosyayaKaydet();
            KategorileriYenile();
            ListeyiYenile(secili);
            NotuGoster(secili);
            Durum(yeni ? $"\"{secili.Baslik}\" notu eklendi ve kaydedildi." : $"\"{secili.Baslik}\" notu güncellendi ve kaydedildi.");
            return true;
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (secili == null)
            {
                MessageBox.Show("Silmek için önce listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"\"{secili.Baslik}\" notu silinsin mi?", "Silme onayı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string baslik = secili.Baslik;
            depo.Sil(secili);
            DosyayaKaydet();
            KategorileriYenile();
            YeniNotModu();
            ListeyiYenile(null);
            Durum($"\"{baslik}\" notu silindi.");
        }

        private void BtnDisaAktar_Click(object sender, EventArgs e)
        {
            if (secili == null)
            {
                MessageBox.Show("Dışa aktarmak için önce bir not seçin veya kaydedin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!DegisiklikleriSor()) return;

            saveFileDialog.FileName = TxtDisaAktarici.DosyaAdiOner(secili);
            if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                TxtDisaAktarici.DisaAktar(secili, saveFileDialog.FileName);
                Durum("Not dışa aktarıldı: " + saveFileDialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Yardımcılar ----------

        /// <summary>Notları JSON dosyasına yazar; hata olursa kullanıcıyı uyarır ama uygulama çalışmaya devam eder.</summary>
        private void DosyayaKaydet()
        {
            try
            {
                depo.Kaydet();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar dosyaya kaydedilemedi:\n" + ex.Message, "Kaydetme hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Durum(string mesaj) => lblDurum.Text = $"[{DateTime.Now:HH:mm:ss}] {mesaj}";

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!DegisiklikleriSor())
                e.Cancel = true;
        }
    }
}
