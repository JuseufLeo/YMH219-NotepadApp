using System.Text;

namespace NotepadApp
{
    /// <summary>Bir notu düz metin (.txt) dosyası olarak dışa aktarır.</summary>
    public static class TxtDisaAktarici
    {
        public static void DisaAktar(Not not, string dosyaYolu)
        {
            using var writer = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true));
            writer.WriteLine(not.Baslik);
            writer.WriteLine(new string('=', Math.Max(not.Baslik.Length, 10)));
            if (!string.IsNullOrWhiteSpace(not.Kategori))
                writer.WriteLine($"Kategori      : {not.Kategori}");
            writer.WriteLine($"Oluşturma     : {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
            writer.WriteLine($"Son düzenleme : {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
            writer.WriteLine();
            writer.Write(not.Icerik);
        }

        /// <summary>Not başlığından Windows'ta geçerli bir dosya adı üretir.</summary>
        public static string DosyaAdiOner(Not not)
        {
            string ad = not.Baslik;
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            ad = ad.Trim();
            if (ad.Length == 0) ad = "not";
            if (ad.Length > 60) ad = ad[..60];
            return ad + ".txt";
        }
    }
}
