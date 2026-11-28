using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace NotepadApp
{
    /// <summary>
    /// Notları bir List&lt;Not&gt; içinde yönetir (ekle, güncelle, sil, filtrele) ve
    /// System.Text.Json ile JSON dosyasına serileştirerek kalıcı hâle getirir.
    /// </summary>
    public class NotDeposu
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,                                    // dosya insan tarafından da okunabilsin
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping    // Türkçe karakterler ç gibi kaçışsız yazılsın
        };

        private readonly List<Not> notlar = new List<Not>();

        /// <summary>Notların saklandığı JSON dosyasının yolu.</summary>
        public string DosyaYolu { get; }

        public IReadOnlyList<Not> Notlar => notlar;

        public NotDeposu(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        // ---------- Koleksiyon işlemleri ----------

        public Not Ekle(string baslik, string icerik, string kategori)
        {
            BaslikKontrol(baslik);
            var not = new Not(baslik.Trim(), icerik, kategori?.Trim());
            notlar.Add(not);
            return not;
        }

        public void Guncelle(Not not, string baslik, string icerik, string kategori)
        {
            BaslikKontrol(baslik);
            if (!notlar.Contains(not))
                throw new InvalidOperationException("Güncellenecek not bulunamadı.");
            not.Guncelle(baslik.Trim(), icerik, kategori?.Trim());
        }

        public bool Sil(Not not) => notlar.Remove(not);

        /// <summary>Arama metnine ve kategoriye uyan notlar, en son düzenlenen en üstte.</summary>
        public List<Not> Filtrele(string aranan, string kategori) =>
            notlar.Where(n => n.Iceriyor(aranan)
                           && (string.IsNullOrEmpty(kategori)
                               || n.Kategori.Equals(kategori, StringComparison.CurrentCultureIgnoreCase)))
                  .OrderByDescending(n => n.DuzenlemeTarihi)
                  .ToList();

        /// <summary>Notlarda kullanılan farklı kategoriler (alfabetik).</summary>
        public List<string> Kategoriler() =>
            notlar.Select(n => n.Kategori)
                  .Where(k => !string.IsNullOrWhiteSpace(k))
                  .Distinct(StringComparer.CurrentCultureIgnoreCase)
                  .OrderBy(k => k)
                  .ToList();

        private static void BaslikKontrol(string baslik)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Not başlığı boş olamaz.");
        }

        // ---------- Dosya işlemleri (serileştirme) ----------

        /// <summary>
        /// Tüm notları JSON olarak dosyaya yazar. Önce geçici dosyaya yazılır, sonra asıl dosyanın yerine konur;
        /// böylece yazma yarıda kesilse bile eski not dosyası bozulmaz.
        /// </summary>
        public void Kaydet()
        {
            string klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string json = JsonSerializer.Serialize(notlar, JsonAyarlari);
            string geciciDosya = DosyaYolu + ".tmp";
            using (var writer = new StreamWriter(geciciDosya, false, new UTF8Encoding(false)))
            {
                writer.Write(json);
            }
            File.Move(geciciDosya, DosyaYolu, true);
        }

        /// <summary>
        /// Notları JSON dosyasından okur. Dosya yoksa (ilk çalıştırma) false döner ve liste boş kalır.
        /// Dosya bozuksa bir yedeğini alır ve NotYuklemeException fırlatır.
        /// </summary>
        public bool Yukle()
        {
            notlar.Clear();
            if (!File.Exists(DosyaYolu))
                return false;

            string json;
            using (var reader = new StreamReader(DosyaYolu, Encoding.UTF8))
            {
                json = reader.ReadToEnd();
            }

            List<Not> okunan;
            try
            {
                okunan = JsonSerializer.Deserialize<List<Not>>(json, JsonAyarlari);
            }
            catch (JsonException ex)
            {
                // Bozuk dosyayı kaybetmemek için kopyasını al; uygulama boş listeyle devam eder
                string yedek = Path.Combine(Path.GetDirectoryName(DosyaYolu) ?? "",
                    $"notlar_bozuk_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                File.Copy(DosyaYolu, yedek, true);
                throw new NotYuklemeException(
                    "Not dosyası bozuk olduğu için okunamadı. Dosyanın bir kopyası alındı:\n" + yedek, yedek, ex);
            }

            if (okunan != null)
                notlar.AddRange(okunan.Where(n => n != null && !string.IsNullOrWhiteSpace(n.Baslik)));
            return true;
        }
    }
}
