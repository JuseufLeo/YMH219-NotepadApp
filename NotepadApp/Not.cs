namespace NotepadApp
{
    /// <summary>
    /// Tek bir not: başlık, içerik, kategori ve oluşturma/düzenleme tarihleri.
    /// Özellikler public get/set olduğu için System.Text.Json ile doğrudan serileştirilebilir.
    /// </summary>
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public string Kategori { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        /// <summary>JSON'dan okunurken kullanılan boş yapıcı.</summary>
        public Not() { }

        public Not(string baslik, string icerik, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik ?? "";
            Kategori = kategori ?? "";
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        /// <summary>Notun içeriğini değiştirir ve düzenleme tarihini günceller.</summary>
        public void Guncelle(string baslik, string icerik, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik ?? "";
            Kategori = kategori ?? "";
            DuzenlemeTarihi = DateTime.Now;
        }

        /// <summary>Aranan metin başlıkta veya içerikte geçiyor mu? (büyük/küçük harf duyarsız)</summary>
        public bool Iceriyor(string aranan) =>
            string.IsNullOrWhiteSpace(aranan)
            || Baslik.Contains(aranan.Trim(), StringComparison.CurrentCultureIgnoreCase)
            || Icerik.Contains(aranan.Trim(), StringComparison.CurrentCultureIgnoreCase);

        /// <summary>Not listesinde görünen metin.</summary>
        public override string ToString() => $"{Baslik}   ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
    }
}
